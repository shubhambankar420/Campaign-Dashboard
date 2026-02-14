# Ad Campaign Dashboard

Simple dashboard to manage ad campaign statuses. Built with .NET Core and React.

## Running It

**Backend:**
```bash
cd Backend
dotnet run
```

**Frontend:**
```bash
cd Frontend
npm install
npm run dev
```

Open http://localhost:3000

## What It Does

- Shows campaigns in a table
- Change status with dropdown (Active/Paused/Archived)
- UI updates instantly, reverts if the server rejects it
- API protected with key in header

## Rules

Active campaigns can only be paused, not archived directly. You'll see an error if you try.

## API
```
GET  /api/campaigns
POST /api/campaigns/{id}/status
```

Status endpoint needs `X-API-KEY: Ad-Api-Key-123` header.

## Files

- `Backend/` - .NET API, reads from campaigns.json
- `Frontend/` - React app with optimistic updates
- `EXPLANATION.md` - Answers to assignment questions
