#!/bin/bash

# Ad Campaign Dashboard - Frontend Startup Script

echo "=========================================="
echo "Ad Campaign Dashboard - Frontend"
echo "=========================================="
echo ""

# Check if we're in the correct directory
if [ ! -f "package.json" ]; then
    echo "❌ ERROR: package.json not found!"
    echo ""
    echo "You must run this script from the Frontend directory:"
    echo "  cd Frontend"
    echo "  ./start-frontend.sh"
    echo ""
    exit 1
fi

echo "✓ Found package.json"
echo ""

# Check if node is installed
if ! command -v node &> /dev/null; then
    echo "❌ ERROR: Node.js not found!"
    echo ""
    echo "Please install Node.js 18.x or higher from:"
    echo "  https://nodejs.org/"
    echo ""
    exit 1
fi

echo "✓ Node.js found: $(node --version)"
echo "✓ npm found: $(npm --version)"
echo ""

# Install dependencies if node_modules doesn't exist
if [ ! -d "node_modules" ]; then
    echo "📦 Installing dependencies..."
    npm install
    echo ""
fi

echo "🚀 Starting frontend development server..."
echo "   App will be available at: http://localhost:3000"
echo "   Press Ctrl+C to stop"
echo ""

# Run the application
npm run dev
