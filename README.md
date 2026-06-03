# HealthMonitor

HealthMonitor is a .NET application for checking the health of monitored URLs. It sends HTTP requests to configured endpoints, measures response time, records HTTP status codes, and reports whether each URL is healthy.

## Features

- Performs HTTP health checks for monitored URLs
- Measures response time in milliseconds
- Determines health based on HTTP status code
- Handles request timeouts
- Handles HTTP request failures
- Logs successful checks, warnings, and unexpected errors
- Returns structured health check results for persistence or further processing

## Health Check Behavior

A URL is considered healthy when the HTTP response status code is in the successful range:
