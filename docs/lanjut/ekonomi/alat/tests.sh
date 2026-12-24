#!/bin/bash
# tests.sh <src-root> <dll-dir> : compile each test project with the NUnit shim and run in parallel
S=$1; O=$2; export DOTNET_CLI_TELEMETRY_OPTOUT=1
SDK=/usr/lib/dotnet/sdk/8.0.134; CSC="dotnet $SDK/Roslyn/bincore/csc.dll"
NREF=$(ls -d /usr/lib/dotnet/packs/Microsoft.NETCore.App.Ref/*/ref/net8.0 | tail -1); RR=$(for x in $NREF/*.dll; do echo -r:$x; done)
if [ -z "$NOBUILD" ]; then
echo '[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("GS.Tests.Console")]' > $O/iv_Console.cs
$CSC -nologo -noconfig -nostdlib+ -langversion:9 -nullable:enable -nowarn:CS1591,CS1701,CS1702 -t:exe -out:$O/GS.Console.dll $RR $(ls $O/GS.*.dll | grep -v -E 'Tests|Console' | sed 's/^/-r:/') $O/iv_Console.cs $(find $S/src/Console -name '*.cs' -not -path '*/obj/*')
$CSC -nologo -noconfig -nostdlib+ -optimize+ -langversion:latest -nowarn:CS8632 -t:library -r:$NREF/Microsoft.CSharp.dll -out:$O/shim.dll $RR ~/work/eco/shim_lib.cs || exit 1
for t in Actors Console Core Data Land Economy Events Research Sim Society Trade War; do (
 $CSC -nologo -noconfig -nostdlib+ -langversion:9 -nullable:enable -nowarn:CS1591,CS1701,CS1702,CS8602,CS8604,CS8600,CS8603,CS8625,CS8618,CS8632,CS0436 -t:exe -main:Runner -out:$O/GS.Tests.$t.dll $RR $(ls $O/GS.*.dll | grep -v Tests | sed 's/^/-r:/') -r:$O/Newtonsoft.Json.dll ~/work/eco/shim_run.cs -r:$O/shim.dll $(find $S/tests/$t.Tests -name '*.cs' -not -path '*/obj/*') ; cp $O/Lab.runtimeconfig.json $O/GS.Tests.$t.runtimeconfig.json ) & done; wait
fi
cd $O
for t in Actors Core Data Land Economy Events Research Society Trade War Console; do echo "$t 0 1"; done > jobs; for i in 0 1 2 3 4 5; do echo "Sim $i 6" >> jobs; done
[ -n "$ONLY" ] && grep -E "$ONLY" jobs > jobs2 && mv jobs2 jobs
xargs -P ${P:-4} -L1 bash -c 'timeout ${TO:-1500} dotnet GS.Tests.$0.dll "" $1 $2 2>&1 | grep -v -E "^(Full|noAi)"' < jobs
