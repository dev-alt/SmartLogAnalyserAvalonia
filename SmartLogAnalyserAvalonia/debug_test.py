#!/usr/bin/env python3
"""
Simple test to see what the Go IPC server actually returns
"""
import socket
import json
import uuid

def test_ipc_communication():
    # Connect to Unix socket
    sock = socket.socket(socket.AF_UNIX, socket.SOCK_STREAM)
    try:
        sock.connect("/tmp/smart-log-analyser.sock")
        print("Connected to IPC server")
        
        # Send analyze request
        request = {
            "id": str(uuid.uuid4()),
            "action": "analyze",
            "logFile": "/var/log/nginx/access.log",  # adjust path as needed
            "options": {
                "enableSecurity": True,
                "enablePerformance": True,
                "generateHtml": True
            }
        }
        
        request_json = json.dumps(request) + "\n"
        sock.send(request_json.encode())
        print(f"Sent request: {request_json.strip()}")
        
        # Read response
        response_data = ""
        while True:
            chunk = sock.recv(1024).decode()
            if not chunk:
                break
            response_data += chunk
            if "\n" in response_data:
                break
        
        print(f"Received response: {response_data.strip()}")
        
        # Try to parse JSON
        try:
            response_obj = json.loads(response_data.strip())
            print("Parsed JSON successfully:")
            print(json.dumps(response_obj, indent=2))
        except json.JSONDecodeError as e:
            print(f"JSON parse error: {e}")
            
    except Exception as e:
        print(f"Error: {e}")
    finally:
        sock.close()

if __name__ == "__main__":
    test_ipc_communication()