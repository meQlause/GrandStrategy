#!/bin/bash
# sync.sh <repo dir> <name>: copy sources to ~/work/src/<name> without the project analyzers and NuGet packages
set -e
R=$1; B=~/work/src/$2; rm -rf "$HOME/work/src/${2:?}"; mkdir -p "$B"
tar -C "$R" --exclude bin --exclude obj -cf - src tests data | tar -C "$B" -xf -
J=$(ls /usr/lib/dotnet/sdk/*/Newtonsoft.Json.dll | head -1)
cat > "$B/Directory.Build.props" <<'X'
<Project>
  <PropertyGroup>
    <LangVersion>9.0</LangVersion><Nullable>enable</Nullable>
    <TreatWarningsAsErrors>false</TreatWarningsAsErrors>
    <EnableNETAnalyzers>false</EnableNETAnalyzers>
    <ImplicitUsings>disable</ImplicitUsings><Deterministic>true</Deterministic>
    <AssemblyName>GS.$(MSBuildProjectName)</AssemblyName><RootNamespace>$(AssemblyName)</RootNamespace>
  </PropertyGroup>
</Project>
X
REF="<Reference Include=\"Newtonsoft.Json\"><HintPath>$J</HintPath></Reference>"
sed -i "s#<PackageReference Include=\"Newtonsoft.Json\".*#$REF#" "$B/src/Data/Data.csproj"
sed -i "s#</Project>#  <ItemGroup>$REF</ItemGroup>\n</Project>#" "$B/src/Sim/Sim.csproj"
