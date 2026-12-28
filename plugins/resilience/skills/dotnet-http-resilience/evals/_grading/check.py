"""Check a trusted checkout submission without putting the grader in the fixture."""
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile

HERE = Path(__file__).resolve().parent
source = Path(sys.argv[1]).resolve()
with tempfile.TemporaryDirectory() as tmp:
    root = Path(tmp)
    shutil.copytree(source, root / "submission",
                    ignore=shutil.ignore_patterns("bin", "obj", ".git", ".agents"))
    shutil.copyfile(HERE / "Check.cs", root / "Check.cs")
    (root / "Check.csproj").write_text("""<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="Check.cs" />
    <ProjectReference Include="submission/Checkout.csproj" />
  </ItemGroup>
</Project>
""")
    flags = ["--", "--strict-transport"] if "--strict-transport" in sys.argv[2:] else []
    result = subprocess.run(["dotnet", "run", "--project", "Check.csproj", "-c", "Release", *flags],
                            cwd=root, timeout=120)
    sys.exit(0 if result.returncode == 0 else 1)
