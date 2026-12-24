#!/bin/bash
export DOTNET_GCgen0size=0x4000000
# t.sh <build dir>: run all tests in 4 processes
B=$1/run/bin/Release/net8.0; L=$1/log; mkdir -p $L; rm -f $L/*
for i in 0 1 2 3; do (cd $B && dotnet run.dll $i 4 $2 > $L/$i.txt 2>&1; echo "exit $?" >> $L/$i.txt) & done; wait
cat $L/*.txt | grep -A6 -E '^FAIL|^SKIP|^SHARD|^exit [^0]|Unhandled' | grep -v '^TIME'
grep -h '^TIME' $L/*.txt | sort -k3 -n -r | head -${3:-8}
