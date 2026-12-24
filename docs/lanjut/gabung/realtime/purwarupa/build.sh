#!/bin/bash
# build.sh <src-root> <outdir> : compile all sim modules with Roslyn, no nuget, no analyzers
set -e
S=$1; O=$2; mkdir -p $O
CSC="dotnet /usr/lib/dotnet/sdk/8.0.134/Roslyn/bincore/csc.dll"
REF=$(ls -d /usr/lib/dotnet/packs/NETStandard.Library.Ref/*/ref/netstandard2.1)
NJ=/usr/lib/dotnet/sdk/8.0.134/Newtonsoft.Json.dll
c(){ n=$1; shift; r=""; for d in "$@"; do r="$r -r:$O/GS.$d.dll"; done
 iv=""; f=$O/iv_$n.cs; echo "[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"RtBench\")]" > $f
 $CSC -nologo -noconfig -nostdlib+ -optimize+ -deterministic+ -langversion:9 -nullable:enable -nowarn:CS1591,CS1701,CS1702 -t:library -debug:portable -out:$O/GS.$n.dll $(for x in $REF/*.dll; do echo -r:$x; done) $NJREF $r $f $(find $S/src/$n -name '*.cs' -not -path '*/obj/*') ; }
NJREF="-r:$NJ"
c Core; c Economy Core; c Events Core; c Research Core
c Actors Core & c Society Core Economy & c Trade Core Economy & c War Core Economy & c Data Core Events Research & wait
c Sim Core Economy Trade Society Actors War Events Research Data
cp $NJ $O/
