#!/usr/bin/env python3
"""Encrypt GMAIL_USER and GMAIL_APP_PASSWORD from .env into a MauiAsset.

Output: Resources/Raw/gmailsettings.json
Each value is base64(IV + AES-256-CBC ciphertext), key derived with PBKDF2-SHA256.
The app decrypts it at runtime in Services/PasswordResetService.cs.
"""
import base64
import hashlib
import json
import os
from pathlib import Path

from cryptography.hazmat.primitives.ciphers import Cipher, algorithms, modes
from cryptography.hazmat.primitives import padding

ROOT = Path(__file__).resolve().parent.parent
ENV_PATH = ROOT / ".env"
OUT_PATH = ROOT / "Resources" / "Raw" / "gmailsettings.json"

# Must match the values in Services/PasswordResetService.cs
PASSPHRASE = b"SWTProject-GmailSmtp-Key-v1"
SALT = b"SWT-Gmail-Salt-v1"
ITERATIONS = 100000


def load_env(path: Path) -> dict:
    env = {}
    for line in path.read_text(encoding="utf-8").splitlines():
        line = line.strip()
        if not line or line.startswith("#") or "=" not in line:
            continue
        key, value = line.split("=", 1)
        env[key.strip()] = value.strip().strip('"').strip("'")
    return env


def derive_key() -> bytes:
    return hashlib.pbkdf2_hmac("sha256", PASSPHRASE, SALT, ITERATIONS, dklen=32)


def encrypt(plain: str, key: bytes) -> str:
    iv = os.urandom(16)
    padder = padding.PKCS7(128).padder()
    padded = padder.update(plain.encode("utf-8")) + padder.finalize()
    cipher = Cipher(algorithms.AES(key), modes.CBC(iv))
    encryptor = cipher.encryptor()
    ciphertext = encryptor.update(padded) + encryptor.finalize()
    return base64.b64encode(iv + ciphertext).decode("ascii")


def main() -> None:
    env = load_env(ENV_PATH)
    user = env.get("GMAIL_USER")
    app_password = env.get("GMAIL_APP_PASSWORD")
    if not user or not app_password:
        raise SystemExit("Missing GMAIL_USER or GMAIL_APP_PASSWORD in .env")

    key = derive_key()
    data = {
        "User": encrypt(user, key),
        "AppPassword": encrypt(app_password, key),
    }
    OUT_PATH.parent.mkdir(parents=True, exist_ok=True)
    OUT_PATH.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
    print(f"Wrote encrypted Gmail settings to {OUT_PATH}")


if __name__ == "__main__":
    main()
