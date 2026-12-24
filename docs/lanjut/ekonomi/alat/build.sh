#!/bin/bash
# build.sh <src-root> <outdir> : compile sim modules + lab
set -e
S=$1; O=$2; mkdir -p $O
CSC="dotnet /usr/lib/dotnet/sdk/8.0.134/Roslyn/bincore/csc.dll"
REF=$(ls -d /usr/lib/dotnet/packs/NETStandard.Library.Ref/*/ref/netstandard2.1)
NREF=$(ls -d /usr/lib/dotnet/packs/Microsoft.NETCore.App.Ref/*/ref/net8.0 | tail -1)
NJ=/usr/lib/dotnet/sdk/8.0.134/Newtonsoft.Json.dll
c(){ n=$1; shift; r=""; for d in "$@"; do r="$r -r:$O/GS.$d.dll"; done
 iv=""; f=$O/iv_$n.cs; echo "[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"Lab\")]" > $f
 for t in Core Land Economy Sim War Data Actors Society Trade Events Research; do echo "[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"GS.Tests.$t\")]" >> $f; done
 $CSC -nologo -noconfig -nostdlib+ -optimize+ -deterministic+ -langversion:9 -nullable:enable -nowarn:CS1591,CS1701,CS1702 -t:library -debug:portable -out:$O/GS.$n.dll $(for x in $REF/*.dll; do echo -r:$x; done) -r:$NJ $r $f $(find $S/src/$n -name '*.cs' -not -path '*/obj/*') ; }
c Core; [ -d $S/src/Land ] && c Land; c Economy Core; c Events Core; c Research Core
c Actors Core & c Society Core Economy & c Trade Core Economy & c War Core Economy & c Data Core Events Research & wait
c Sim Core Economy Trade Society Actors War Events Research Data
cp $NJ $O/
$CSC -nologo -noconfig -nostdlib+ -optimize+ -langversion:latest -nowarn:CS1591,CS1701,CS1702,CS8632 -t:exe -out:$O/Lab.dll $(for x in $NREF/*.dll; do echo -r:$x; done) $(for x in $O/GS.*.dll; do echo -r:$x; done) ~/work/eco/lab/*.cs
cat > $O/Lab.runtimeconfig.json <<J
{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.0"},"configProperties":{"System.GC.Concurrent":false}}}
J
