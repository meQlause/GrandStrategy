#!/bin/bash
# lint.sh: format the changed files of the working tree in ~/work/real2 and copy back, then build with the real analyzers
R=/home/user/grandstrategy; cd $R; git add -A; T=$(git write-tree); C=$(git commit-tree $T -p HEAD -m tmp); cd ~/work/real2; git checkout -q -f $C; sed -i 's/8.0.427/8.0.100/' global.json
CH=$(git diff --name-only --diff-filter=AMR ${BASE:-ef76f57} HEAD -- '*.cs' | grep -vxFf /tmp/preformat.txt); dotnet csharpier format $CH | tail -1; for f in $CH; do cmp -s $f $R/$f || { cp $f $R/$f; echo "reformatted $f"; }; done
echo "unformatted now vs before:"; dotnet csharpier check . 2>&1 | sed -n 's/^Error \.\/\([^ ]*\) .*/\1/p' | sort | comm -13 /tmp/preformat.txt -
dotnet build GrandStrategy.sln -c Release --nologo -v q -m:3 -p:TreatWarningsAsErrors=false > /tmp/b2.txt 2>&1; tail -4 /tmp/b2.txt
grep -oE '(src|tests)/[^ ]+\.cs\([0-9,]+\): (error|warning) .*' /tmp/b2.txt | sed 's/ \[.*//; s/ (https.*//' | sort -u > /tmp/be2.txt; echo NEW:; sed -E 's/\([0-9,]+\)//' /tmp/be2.txt | sort | comm -13 /tmp/x1 - 
