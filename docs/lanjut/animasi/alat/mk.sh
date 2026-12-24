#!/bin/bash
# mk.sh <git-ref|WORK> <outdir>: build copy with project analyzers and NuGet packages stripped
set -e
R=/home/user/grandstrategy; O=$2; mkdir -p $O
if [ "$1" = WORK ]; then rsync -a --delete --exclude bin --exclude obj --exclude /data/ $R/{src,tests,tools/bench} $O/; rsync -a --delete $R/data $O/; else
 git -C $R archive $1 src tests tools/bench data | (rm -rf $O/src $O/tests $O/tools $O/data; tar x -C $O); fi
ln -sfn $R/unity $O/unity; ln -sfn $R/docs $O/docs
NJ=/usr/lib/dotnet/sdk/8.0.134/Newtonsoft.Json.dll
cat > $O/Directory.Build.props <<X
<Project><ItemGroup><Reference Include="Newtonsoft.Json"><HintPath>$NJ</HintPath></Reference></ItemGroup><PropertyGroup><LangVersion>9.0</LangVersion><Nullable>enable</Nullable><TreatWarningsAsErrors>true</TreatWarningsAsErrors><EnableNETAnalyzers>false</EnableNETAnalyzers><ImplicitUsings>disable</ImplicitUsings><Deterministic>true</Deterministic><AssemblyName>GS.\$(MSBuildProjectName)</AssemblyName><RootNamespace>\$(AssemblyName)</RootNamespace><NuGetAudit>false</NuGetAudit></PropertyGroup></Project>
X
find $O/src $O/tests $O/tools $O/bench -name '*.csproj' 2>/dev/null | while read f; do
 sed -i -E "s#<PackageReference Include=\"NUnit\"[^>]*/>#<ProjectReference Include=\"$O/nunit/nunit.csproj\" />#; /<PackageReference/d" $f; done
mkdir -p $O/run $O/nunit; cp ~/work/shim/nunit/* $O/nunit/ 2>/dev/null || true; cp ~/work/shim/runner/Program.cs $O/run/
{ echo '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><Nullable>disable</Nullable><LangVersion>latest</LangVersion><AssemblyName>run</AssemblyName></PropertyGroup><ItemGroup>'
 for p in $O/tests/*/*.csproj; do echo "<ProjectReference Include=\"$p\" />"; done; echo "<ProjectReference Include=\"$O/nunit/nunit.csproj\" />"; echo '</ItemGroup></Project>'; } > $O/run/run.csproj
printf "<configuration><packageSources><clear /></packageSources></configuration>" > $O/NuGet.config; cd $O; dotnet build run/run.csproj -c Release --nologo -v q 2>&1 | grep -E 'error|warn|Warn|Error|Elapsed' | sort -u | head -40
