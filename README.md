# QuestBoard (Co-op Gaming Task Tracker)

A lightweight Kanban board built for co-op gaming squads (e.g., Valheim, Terraria) to coordinate goals, base upgrades, and resource gathering without losing track in chat.

## MVP v1 Scope
* **User Auth & Squads:** Register/login with JWT authentication, create a gaming squad/board, and invite friends via a shareable link or code.
* **Kanban Task Board:** Create, edit, delete, and move task cards across three columns (`To Do`, `In Progress`, `Done`) with assignee avatars and tags (e.g., *Farming*, *Boss Prep*, *Building*).
* **Real-Time Sync:** Live board updates via SignalR so all squad members see card movements and new tasks instantly without refreshing.
* **Wiki Item Lookup:** Basic search integration (MediaWiki API) to attach a game item's icon and short description/recipe link directly to a task card.
* **Deployment Ready:** Containerized .NET Web API, Angular SPA, and PostgreSQL database managed via Docker Compose for Linux server deployment.
