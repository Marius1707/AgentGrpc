import os
from setuptools import setup, find_packages

here = os.path.abspath(os.path.dirname(__file__))

def read_file(name):
    path = os.path.join(here, name)
    if os.path.exists(path):
        with open(path, encoding="utf-8") as f:
            return f.read()
    return ""

setup(
    name="python-grpc-project",
    version="0.1.0",
    description="Example gRPC project",
    long_description=read_file("README.md"),
    long_description_content_type="text/markdown",
    packages=find_packages(where="src"),
    package_dir={"": "src"},
    include_package_data=True,
    install_requires=[r for r in read_file("requirements.txt").splitlines() if r and not r.startswith("#")],
    classifiers=[
        "Programming Language :: Python :: 3",
        "License :: OSI Approved :: MIT License",
    ],
)