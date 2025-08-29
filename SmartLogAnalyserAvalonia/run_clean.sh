#!/bin/bash

# Smart Log Analyser GUI - Clean startup script
# Eliminates dconf and D-Bus warnings for WSL/containerized environments

echo "Starting Smart Log Analyser GUI (Clean Mode)"
echo "============================================="

# Set environment variables to disable D-Bus/dconf warnings
export DCONF_PROFILE=""
export GSETTINGS_BACKEND="memory"
export XDG_RUNTIME_DIR="/tmp"
export DBUS_SESSION_BUS_ADDRESS=""
export NO_AT_BRIDGE=1
export GTK_MODULES=""
export QT_ACCESSIBILITY=0

# Redirect stderr temporarily to filter out dconf warnings only
/root/.dotnet/dotnet run 2>&1 | grep -v -E "(dconf-WARNING|Cannot spawn a message bus|Invalid machine ID)"

echo ""
echo "Smart Log Analyser GUI session ended."