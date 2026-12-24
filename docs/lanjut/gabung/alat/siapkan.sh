#!/bin/bash
# siapkan.sh <repo>: put these tools where the scripts expect them (~/work) and point them at the repo
set -e
H=$(cd "$(dirname "$0")" && pwd); R=$(cd "$1" && pwd); W=~/work
mkdir -p $W/shim/nunit $W/shim/runner $W/fp $W/rules $W/unity/stubs $W/unity/ed $W/b
for f in mk t fp unity editor lint nunit; do sed "s#/home/user/grandstrategy#$R#g" $H/$f.sh > $W/shim/$f.sh; chmod +x $W/shim/$f.sh; done
sed "s#/home/user/grandstrategy#$R#g" $H/assets.py > $W/shim/assets.py
cp $H/Shim.cs.txt $W/shim/nunit/Shim.cs; cp $H/Runner.cs.txt $W/shim/runner/Program.cs; cp $H/Fingerprint.cs.txt $W/fp/Program.cs
cp $H/stub-ui.cs.txt $W/unity/stubs/ui.cs; cp $H/stub-editor.cs.txt $W/unity/ed/ed.cs; cp $H/stub-urp.cs.txt $W/unity/ed/urp.cs
cp $H/RulesRoslyn.cs.txt $W/rules/Program.cs; cp $H/rules.csproj.txt $W/rules/rules.csproj
cp $H/format-lama.txt /tmp/preformat.txt; cp $H/teguran-lama.txt /tmp/x1
echo '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net8.0</TargetFramework><AssemblyName>nunit.shim</AssemblyName><Nullable>disable</Nullable><LangVersion>latest</LangVersion></PropertyGroup></Project>' > $W/shim/nunit/nunit.csproj
