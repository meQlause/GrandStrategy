#!/bin/bash
# build.sh <name>: ~/work/src/<name> -> ~/work/out/<name>
cd ~/work/lab; mkdir -p ~/work/labs/$1; cp lab.csproj *.cs ~/work/labs/$1/; cd ~/work/labs/$1
dotnet build lab.csproj -c Release -p:Src=$HOME/work/src/$1 -o ~/work/out/$1 2>&1 | grep -E "error|Elapsed" | sort -u | head -${2:-20}
