#!/usr/bin/env python3
"""
將 linux-x64 自含 Gem01Runner、D:\\UW4_REPLAY\\data 與 sweep_colab.py 打包成
tar.xz 並切成 ≤ 9 MB 分段（供 Chrome MCP 上傳 Colab，檔名 gem01_r2.tar.xz.part00..）。
"""
import lzma
import os
import shutil
import tarfile
from pathlib import Path

PKG_DIR = Path(r"D:\UW4_ALGO\_gem\worklog\gem01\colab_pkg")
BIN_DIR = PKG_DIR / "bin"
DATA_DIR = Path(r"D:\UW4_REPLAY\data")
SAVES_DIR = Path(r"D:\UW4_REPLAY\saves")
SWEEP_PY = PKG_DIR / "sweep_colab.py"
OUT_DIR = PKG_DIR / "chunks"
TAR_XZ = PKG_DIR / "gem01_r2.tar.xz"
CHUNK_SIZE = 9 * 1024 * 1024  # 9 MB (below Chrome 10 MB upload cap)


def main():
    if not (BIN_DIR / "Gem01Runner").exists():
        raise FileNotFoundError(f"找不到 linux-x64 執行檔：{BIN_DIR / 'Gem01Runner'}")
    if OUT_DIR.exists():
        shutil.rmtree(OUT_DIR)
    OUT_DIR.mkdir(parents=True, exist_ok=True)

    print("建立 gem01_r2.tar.xz ...")
    with tarfile.open(TAR_XZ, "w:xz", preset=6) as tf:
        # 1. bin/
        for root, _, files in os.walk(BIN_DIR):
            for fn in files:
                full = Path(root) / fn
                if fn.endswith(".pdb"):
                    continue
                rel = full.relative_to(PKG_DIR).as_posix()
                ti = tf.gettarinfo(str(full), arcname=rel)
                if fn == "Gem01Runner":
                    ti.mode = 0o755
                with open(full, "rb") as f:
                    tf.addfile(ti, f)
        # 2. data/
        for root, _, files in os.walk(DATA_DIR):
            for fn in files:
                full = Path(root) / fn
                rel = "data/" + full.relative_to(DATA_DIR).as_posix()
                tf.add(str(full), arcname=rel)
        # 2b. saves/
        for root, _, files in os.walk(SAVES_DIR):
            for fn in files:
                full = Path(root) / fn
                rel = "saves/" + full.relative_to(SAVES_DIR).as_posix()
                tf.add(str(full), arcname=rel)
        # 3. sweep_colab.py
        ti = tf.gettarinfo(str(SWEEP_PY), arcname="sweep_colab.py")
        ti.mode = 0o755
        with open(SWEEP_PY, "rb") as f:
            tf.addfile(ti, f)

    total = TAR_XZ.stat().st_size
    print(f"tar.xz 完成：{total / (1024*1024):.2f} MB")

    parts = []
    with open(TAR_XZ, "rb") as fin:
        idx = 0
        while True:
            buf = fin.read(CHUNK_SIZE)
            if not buf:
                break
            p = OUT_DIR / f"gem01_r2.tar.xz.part{idx:02d}"
            p.write_bytes(buf)
            parts.append(p)
            idx += 1

    print(f"共切成 {len(parts)} 片（≤ 9 MB）：")
    for p in parts:
        print(f"  {p.name} ({p.stat().st_size / (1024*1024):.2f} MB)")


if __name__ == "__main__":
    main()
