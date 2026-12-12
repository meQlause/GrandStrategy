import subprocess
import sys
import tempfile
from pathlib import Path

BAD = """public class Bad
{
    // note
    public void Run(int a, int bb, int ccc, int ddd, int eee) { var x = 1; }
    public void Unused() { }
}
"""
GOOD = """public class Good
{
    public Good() { }

    public int Total(int count) => Helper(count);

    private int Helper(int value) => value + 1;

    public static int Main() => 0;

    [Test]
    public void Check() => Total(2);
}
"""
PROJECT = '<Project Sdk="Microsoft.NET.Sdk"><ItemGroup>{items}</ItemGroup></Project>'
REF = '<ProjectReference Include="..\\{name}\\{name}.csproj" />'


def project(refs=()):
    return PROJECT.replace("{items}", "".join(REF.replace("{name}", name) for name in refs))


def run(files):
    with tempfile.TemporaryDirectory() as root:
        for name, text in files.items():
            target = Path(root, name)
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_text(text)
        result = subprocess.run([sys.executable, Path(__file__).with_name("check_rules.py"), root],
                                capture_output=True, text=True)
        return result.returncode, result.stdout


def expect_fail(files, *messages):
    code, out = run(files)
    assert code == 1, out
    for expected in messages:
        assert expected in out, f"missing: {expected}\n{out}"


expect_fail({"src/Core/Sample.cs": BAD}, "comments are not allowed", "5 parameters", "name 'x'", "name 'a'",
            "'Unused' is never used", "'Run' is never used")
expect_fail({"src/Core/Core.csproj": project(["Economy"]), "src/Economy/Economy.csproj": project(["Core"])},
            "'Core' may not reference 'Economy'", "cycle")
expect_fail({"src/War/War.csproj": project(["Trade"])}, "'War' may not reference 'Trade'")
expect_fail({"tests/Core.Tests/Core.Tests.csproj": project(["Economy"])}, "'Core.Tests' may not reference 'Economy'")
expect_fail({"src/Core/Core.csproj": '<Project><ItemGroup><PackageReference Include="Newtonsoft.Json" />'
                                      "</ItemGroup></Project>"}, "allowed only in Data")
code, out = run({"src/Core/Sample.cs": GOOD, "src/Economy/Economy.csproj": project(["Core"]),
                 "tests/Core.Tests/Core.Tests.csproj": project(["Core"])})
assert code == 0, out
print("test_check_rules: OK")
