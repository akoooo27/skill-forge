"""Run the synthetic HTTP drill with an existing Dev Proxy 4.1.0 binary."""
import argparse
import os
from pathlib import Path
import shutil
import socket
import subprocess
import tempfile
import time

HERE = Path(__file__).resolve().parent
LOCAL = "127.0.0.1"


def run(binary, work):
    env = {k: v for k, v in os.environ.items() if k.upper() in {
        "PATH", "SYSTEMROOT", "DOTNET_ROOT", "WINDIR", "LANG", "LC_ALL"}}
    env.update(CI="true", HOME=work, USERPROFILE=work, TMPDIR=work, TEMP=work, TMP=work,
               XDG_CONFIG_HOME=work, XDG_DATA_HOME=work, DOTNET_CLI_TELEMETRY_OPTOUT="1")
    version = subprocess.check_output([binary, "--version"], cwd=work, env=env, text=True, timeout=10)
    if version.strip() != "4.1.0":
        raise SystemExit("This drill expects Dev Proxy 4.1.0. Verify flags before changing versions.")
    subprocess.run(["dotnet", "build", "-c", "Release", "-warnaserror"], cwd=HERE, check=True)
    with socket.socket() as proxy, socket.socket() as api:
        proxy.bind((LOCAL, 0))
        api.bind((LOCAL, 0))
        port, api_port = proxy.getsockname()[1], api.getsockname()[1]
    command = [binary, "--as-system-proxy", "false", "--install-cert", "false", "--no-first-run",
               "--no-watch", "--no-color", "--ip-address", LOCAL, "--api-ip-address", LOCAL,
               "--port", str(port), "--api-port", str(api_port), "--timeout", "30",
               "--config-file", str(HERE / "devproxyrc.json")]
    # The management API can print credentials. Keep all proxy output private.
    with subprocess.Popen(command, cwd=work, env=env, stdin=subprocess.DEVNULL,
                          stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT) as child:
        try:
            until = time.monotonic() + 15
            while child.poll() is None and time.monotonic() < until:
                try:
                    with socket.create_connection((LOCAL, port), timeout=.3):
                        break
                except OSError:
                    time.sleep(.1)
            else:
                raise RuntimeError("Dev Proxy failed to start. Check the binary, bundled plugins and ports.")
            subprocess.run(["dotnet", str(HERE / "bin/Release/net11.0/Proxy.dll"), str(port)],
                           check=True, cwd=work, timeout=15)
        finally:
            if child.poll() is None:
                child.terminate()
                try:
                    child.wait(timeout=5)
                except subprocess.TimeoutExpired:
                    child.kill()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--devproxy", default="devproxy")
    binary = shutil.which(parser.parse_args().devproxy)
    if not binary:
        parser.error("Supply an existing executable using --devproxy PATH")
    with tempfile.TemporaryDirectory() as work:
        run(str(Path(binary).resolve()), work)
