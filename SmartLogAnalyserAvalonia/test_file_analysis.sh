#!/bin/bash

echo "=== File Analysis Debugging Test ==="
echo "Testing the specific file path issue..."

FILE_PATH="/root/projects/smart-log-analyser/downloads/107.172.57.70_20250824_141302_nzlmra.nz.access.log"

echo ""
echo "🔍 FILE INVESTIGATION:"
echo "   File Path: $FILE_PATH"
echo "   File Exists: $(test -f "$FILE_PATH" && echo "✅ YES" || echo "❌ NO")"
echo "   File Size: $(stat -f%z "$FILE_PATH" 2>/dev/null || stat -c%s "$FILE_PATH" 2>/dev/null || echo "Unknown")"
echo "   File Permissions: $(ls -la "$FILE_PATH" | cut -d' ' -f1)"
echo "   File Readable: $(test -r "$FILE_PATH" && echo "✅ YES" || echo "❌ NO")"

echo ""
echo "📋 FILE CONTENTS PREVIEW:"
head -3 "$FILE_PATH"
echo "..."
echo "Total lines: $(wc -l < "$FILE_PATH")"

echo ""
echo "🔧 DEBUGGING STEPS:"
echo "   1. Open Smart Log Analyser GUI"
echo "   2. Go to 🔍 Analysis tab"
echo "   3. Look at the 'Debug Info' panel"
echo "   4. Click 'Browse...' and select:"
echo "      $FILE_PATH"
echo "   5. Check Debug Info shows:"
echo "      - File: '/root/projects/smart-log-analyser/downloads/...'"
echo "      - Exists: True"
echo "      - Can Analyze: True"
echo "   6. The 'Analyze Now' button should be BLUE (clickable)"
echo "   7. If still grey, check the debug panel for clues"

echo ""
echo "⚠️  COMMON ISSUES & FIXES:"
echo "   Issue: Button still grey after file selection"
echo "   Fix 1: Check 'Debug Info' panel shows 'Exists: True'"
echo "   Fix 2: Verify 'Analyzing: False' (not stuck in analysis mode)"
echo "   Fix 3: Try a different file path or copy file to local directory"
echo ""
echo "   Issue: File exists but shows as 'Exists: False'"
echo "   Fix 1: Check file permissions (should be readable)"
echo "   Fix 2: Try absolute path without spaces/special characters"
echo "   Fix 3: Copy file to simpler path like /tmp/test.log"

echo ""
echo "🧪 TEST WITH SIMPLE FILE:"
# Create a simple test file
cat > /tmp/test_access.log << 'EOF'
192.168.1.1 - - [24/Aug/2025:14:13:02 +1200] "GET /index.html HTTP/1.1" 200 1234
192.168.1.2 - - [24/Aug/2025:14:13:03 +1200] "POST /login HTTP/1.1" 404 567
192.168.1.3 - - [24/Aug/2025:14:13:04 +1200] "GET /api/data HTTP/1.1" 500 890
EOF

echo "✅ Created test file: /tmp/test_access.log"
echo "   Try this file if the original doesn't work"
echo "   This eliminates path/permission issues"

echo ""
echo "🎯 EXPECTED BEHAVIOR:"
echo "   1. Select file → Debug shows 'Exists: True'"
echo "   2. Can Analyze: True"
echo "   3. Button becomes blue and clickable"
echo "   4. Click → Status changes to 'Connecting...' then 'Analyzing...'"
echo "   5. Results appear or clear error message shows"

echo ""
echo "If button is still grey after following these steps, there's a logic bug in CanAnalyze property."