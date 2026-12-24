#!/bin/bash
# lint.sh: sync working tree src/Shapes + tests/Shapes.Tests to ~/work/real, format, analyzers
R=/home/user/grandstrategy; cd ~/work/real; for d in src/Shapes tests/Shapes.Tests; do mkdir -p $d; find $d -name "*.cs" -not -path "*/obj/*" -delete; (cd $R/$d && tar c --exclude=bin --exclude=obj .) | tar x -C $d; done; cp $R/GrandStrategy.sln $R/.editorconfig .; cp $R/tools/lint/* tools/lint/ 2>/dev/null
sed -i 's/8.0.427/8.0.100/' global.json
dotnet tool restore >/dev/null 2>&1; dotnet csharpier format src/Shapes tests/Shapes.Tests | tail -3
for d in src/Shapes tests/Shapes.Tests; do (cd $d && tar c --exclude=bin --exclude=obj .) | tar x -C $R/$d; done
dotnet build tests/Shapes.Tests -c Release --nologo -v q -p:TreatWarningsAsErrors=false 2>&1 | grep -oE '(src|tests)/[^ ]+\.cs\([0-9,]+\): (error|warning) .*|error .*' | sed 's/ \[.*//; s/ (https.*//' | sort -u > /tmp/lint.txt; sed -E 's/.*(error|warning) ([A-Z0-9]+):.*/\2/' /tmp/lint.txt | sort | uniq -c | sort -rn
python3 tools/lint/check_rules.py . | grep -i "shapes\|OK" > /tmp/rules.txt; sed -E 's/.*: //' /tmp/rules.txt | sed -E "s/'[^']*'/X/;s/[0-9]+/N/g;s/^[^ ]+\(\)/F()/" | sort | uniq -c | sort -rn | head -20
