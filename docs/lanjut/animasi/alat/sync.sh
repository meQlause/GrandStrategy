#!/bin/bash
R=/home/user/grandstrategy; B=/root/work/build/tree
mkdir -p $B
rsync -a --delete --exclude bin --exclude obj $R/src $R/tests $B/
cat > $B/Directory.Build.props <<'P'
<Project><PropertyGroup><LangVersion>9.0</LangVersion><Nullable>enable</Nullable><ImplicitUsings>disable</ImplicitUsings><AssemblyName>GS.$(MSBuildProjectName)</AssemblyName><RootNamespace>$(AssemblyName)</RootNamespace><TreatWarningsAsErrors>false</TreatWarningsAsErrors><NuGetAudit>false</NuGetAudit></PropertyGroup><ItemGroup><Reference Include="Newtonsoft.Json"><HintPath>/usr/lib/dotnet/sdk/8.0.134/Newtonsoft.Json.dll</HintPath></Reference></ItemGroup></Project>
P
rm -f $B/global.json
grep -rl 'PackageReference' $B --include=*.csproj | while read f; do sed -i '/PackageReference/d' "$f"; done
cat > $B/NuGet.config <<'P'
<configuration><packageSources><clear /></packageSources></configuration>
P
sed -i 's#<InternalsVisibleTo Include="GS.Tests.Sim" />#<InternalsVisibleTo Include="GS.Tests.Sim" /><InternalsVisibleTo Include="host" />#' $B/src/Sim/Sim.csproj
