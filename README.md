# 🎫 SupportTicketSystem

A role-based **Support Ticket System** backend built with **Clean Architecture** for streamlined ticket intake, triage, assignment, status tracking, threaded communication, notifications, post-resolution ratings, and full audit history.

> **Start Date:** December 10, 2026  
> **Architecture:** Clean Architecture (Domain-Driven Design foundations)  
> **Docs:** ER Diagram located in [`/docs/`](./docs/)

---

## 📌 Key Features

- **User & Profile Management** — Registration, login, profile updates, and role-based access (`Customer`, `SupportAgent`, `Admin`).
- **Ticket Creation** — Create tickets with title, description, category, and file/screenshot attachments.
- **Ticket Management** — Customers view submitted tickets and can cancel unresolved ones; Support Agents view assigned tickets and can accept or reject them.
- **Status Lifecycle** — Track and update ticket states: `Open` → `In Progress` → `Resolved` → `Closed` (with customer visibility).
- **Threaded Replies** — Two-way conversation history between Customers and Support Agents.
- **Assignment & Reassignment** — Admins assign tickets to agents; agents can reassign tickets to peers.
- **Priority Levels** — `Low`, `Medium`, and `High` priority management by Support Agents and Admins.
- **Notifications** — Alerts for ticket status changes, agent replies, and new ticket assignments.
- **Ratings & Feedback** — Post-resolution customer rating and feedback collection.
- **Ticket History** — Role-scoped history views (customer past tickets, agent handled tickets, admin system-wide view).

---

## 🏗️ Architecture

This project follows **Clean Architecture** to keep business rules independent of frameworks, databases, and external services:

```text
SupportTicketSystem/
├── docs/                           # Architecture notes & ER Diagram
├── src/
│   ├── SupportTicketSystem.Domain/         # Core Entities, Value Objects, Enums, Events, Interfaces
│   ├── SupportTicketSystem.Application/    # Use Cases, DTOs, Validators, CQRS/Services
│   ├── SupportTicketSystem.Infrastructure/ # EF Core, Repositories, File Storage, Notifications
│   └── SupportTicketSystem.API/            # Controllers/Endpoints, Middleware, Auth, DI Setup
└── tests/                          # Unit & Integration Tests
