#!/bin/bash
# build.sh name  -> builds ~/work/<name> into ~/work/out/<name>
cd ~/work/lab; mkdir -p ~/work/labs/$1; cp lab.csproj *.cs ~/work/labs/$1/; cd ~/work/labs/$1
dotnet build lab.csproj -c Release -p:Src=$HOME/work/$1 -o ~/work/out/$1 2>&1 | grep -E "error|Elapsed" | sort -u | head -${2:-20}
