#!/bin/bash

echo "Testing Smart Log Analyser Avalonia GUI"
echo "========================================"

# Check if the Go IPC server is running
if [ -S "/tmp/smart-log-analyser.sock" ]; then
    echo "✓ IPC server socket found at /tmp/smart-log-analyser.sock"
else
    echo "✗ IPC server socket not found. Please start the Go server first."
    echo "   Run: cd /root/projects/smart-log-analyser && go run . --serve"
    exit 1
fi

# Build the application
echo "Building Avalonia application..."
/root/.dotnet/dotnet build

if [ $? -eq 0 ]; then
    echo "✓ Build successful"
else
    echo "✗ Build failed"
    exit 1
fi

echo ""
echo "✓ Application ready to run!"
echo ""
echo "To start the GUI application:"
echo "  Regular mode:  /root/.dotnet/dotnet run"
echo "  Clean mode:    ./run_clean.sh  (suppresses dconf warnings)"
echo ""
echo "Features available:"
echo "• Cross-platform IPC communication (Named Pipes/Unix Sockets)"
echo "• File dialog integration for log file selection"
echo "• Complete analysis workflow with progress indicators"
echo "• Professional results display with security and performance scoring"
echo "• 12 built-in analysis presets"
echo "• SLAQ query interface"
echo "• Clean output mode without system warnings"
echo ""
echo "Sample log file for testing: test_access.log"