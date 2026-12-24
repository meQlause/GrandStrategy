#!/bin/bash
# pasang.sh <folder clone>: siapkan alat di ~/work/aset, ~/work/real, ~/work/unity
set -e
S=$(cd "$(dirname "$0")" && pwd); R=$(cd "${1:-$S/../../../..}" && pwd); W=~/work/aset
mkdir -p $W/build $W/bin $W/w_mil ~/work/unity/stubs ~/work/unity/ed
cp $S/*.sh $S/*.py $S/*.json $S/*.csv $W/
cp $S/forge.cs.txt $W/build/Main.cs; cp $S/forge.csproj.txt $W/build/run.csproj
for f in stub-ui stub-urp; do cp $S/stubs/$f.cs.txt ~/work/unity/stubs/$f.cs; done
cp $S/stubs/stub-editor.cs.txt ~/work/unity/ed/stub-editor.cs
sed -i "s#/home/user/grandstrategy#$R#g; s#@HOME@#$HOME#g" $W/*.py $W/*.sh $W/build/*
[ -e ~/work/real ] || git -C "$R" worktree add --detach ~/work/real >/dev/null
cd $W/build && dotnet build -c Release -o out --nologo -v q
