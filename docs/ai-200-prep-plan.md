# AI-200 Prep Plan: learn by building InvoiceIntelligence

> The working plan, kept in sync with my "AI-200 Prep Hub" page
> (https://claude.ai/artifact/6FdRdHfLp6CTBvA6P8dFcz, which is private to me, so this file is
> the copy Claude Code reads).
> Goal: two mocks in a row at **75% or more**, then book the exam.

## Resume here (any session, any PC)

**For Claude:**
1. Read `CLAUDE.md` and this file, then continue from **Now** in the progress tracker.
2. Check the real state (`git status`, `git log`, read-only `az`) before trusting the tracker.
3. I've given standing permission to keep this file updated. After every reviewed step, quiz or
   mock, update the tracker, score log and trap sheet, plus the Prep Hub page if you can open it.
   Don't wait to be asked.
4. Then remind me to commit and push. Other PCs only see what's been pushed.
5. For Azure tasks, don't give me commands or flags. Give general steps and what to search for on
   Microsoft Learn, so I practise finding the answer there myself.
6. **I write the steps first.** This replaces "Plan" in `CLAUDE.md`. At the start of each milestone,
   give me only the goal and ask for my steps in plain English, without looking anything up. Then
   correct them: what's missing, wrong or out of order. If I'm stuck, give one hint before giving me
   the step. Log how many of the needed steps I got on my own in the score log (for example, "3 of 5").

**For me, at the start of a session:** `git pull`, then tell Claude "continue my AI-200 plan".

**For me, on a new PC:**
1. Clone with `git clone https://Affan1@github.com/Affan1/InvoiceIntelligence.git`.
2. In the repo, set `git config user.name` and `git config user.email` to my personal GitHub
   identity (office laptops default to the office one).
3. Install the Azure CLI, then run `az login --tenant <tenant-id>`. Plain `az login` fails on MFA.
   The tenant id is in the Azure portal, under Microsoft Entra ID.
4. Check that `az account show` says `Practice AI-200`. That's the subscription this project uses.

## Exam facts

- **AI-200: Developing AI Cloud Solutions on Azure**, which earns the Azure AI Cloud Developer
  Associate certification. It replaces AZ-204.
- 120 minutes, pass mark 700/1000, about 40–60 questions. Case studies and interactive items are
  possible. The official practice assessment isn't available yet.
- Domain weights (Microsoft Learn study guide, checked 2 Dec 2026):

| Domain | Weight |
| --- | --- |
| Develop containerized solutions on Azure | 20–25% |
| Develop AI solutions by using Azure data management services | 25–30% |
| Connect to and consume Azure services | 20–25% |
| Secure, monitor, and troubleshoot Azure solutions | 20–25% |

> Note: `docs/ai-200-roadmap.md` says 30–35% for the data domain. The live study guide says
> 25–30%, so go with the study guide.

## Where I stand

- **Services I've used at work** (I only need trap quizzes on these): App Service, Key Vault, App
  Configuration, Azure SQL, Service Bus, Event Grid.
- **Never used** (build first, then quiz): Docker/ACR/Container Apps/KEDA/AKS, Cosmos DB,
  PostgreSQL + pgvector, Azure Managed Redis, Azure Functions, Application Insights /
  OpenTelemetry / KQL.
- **New to the Azure CLI:** I've mostly used the Azure portal, so explain CLI commands by comparing
  them to the portal.
- Where I've used a service, I score well. Where I haven't, I'm guessing.

### Score log

| Date | What | Score | Notes |
| --- | --- | --- | --- |
| 2 Dec 2026 | Warm-up (3 questions) | 1/3 | Missed: az acr build, Key Vault Reader role |
| 2 Dec 2026 | Mock 1, baseline, no preparation | 13/25 (52%) | Containers 2/5 · Data 5/10 · Connect 4/6 · Secure 2/4 |
| 2 Dec 2026 | Lesson quiz: Cosmos partitioning | 2/5 | Never used Cosmos, so do hands-on first |
| 4 Dec 2026 | Milestone 0b quiz: storage access | 2/5 | Missed: role scope, shared keys and SAS, choosing a managed identity |
| 4 Dec 2026 | Round 2: retest, then Service Bus | 4/5 | Got all three earlier misses right. Missed: the `$Default` rule. Next question: Service Bus sessions |

## Project status (as of 3 Dec 2026)

- **Done:** Clean Architecture solution, Aspire AppHost, and `POST /invoices` that validates the
  file (PDF only, 5 MB max) and saves it to Blob at `{tenantId}/{invoiceId}.pdf`.
- **Scaffolded:** the API Dockerfile (currently `COPY . .`), a Worker stub, an `ingest_trigger`
  Function (isolated, with the OpenTelemetry exporter), an empty `main.bicep`, and a build-only CI
  pipeline.
- **Decisions:**
  - Use **real Azure services** directly from the laptop (not Azurite or other emulators), with
    `DefaultAzureCredential` and RBAC.
  - **PostgreSQL** (Azure Database for PostgreSQL + pgvector) replaces Azure SQL for structured
    fields, because Azure SQL isn't on the exam.
  - **Cosmos DB for NoSQL** for chunk vectors and chat history. Qdrant stays local-only, if used.
  - No AKS cluster (it would blow the budget). Practise manifests on Docker Desktop Kubernetes.

## Progress tracker (updated 4 Dec 2026)

**Now: Milestone 1, Containers.** First, I write my own steps for getting the API running in a
container on my laptop.

**Am I really improving?** Two checks:
- [ ] Memory: on or after 11 Dec 2026, 5 new questions on storage access and the `$Default` rule, with
      no revision first. Target: 4/5.
- [ ] Planning: my "steps on my own" score goes up from Milestone 1 to Milestone 3.

Milestone 0, setup:
- [x] Azure CLI installed and signed in to the `Practice AI-200` subscription
- [ ] Budget alerts at 50% and 90% (the $15 budget only has one alert, at 75%)
- [x] Docker Desktop installed (start it before Milestone 1)
- [x] Visual Studio **Azure development** workload

Milestone 0b, real Blob Storage (details below):
- [x] Step 1: resource group and storage account (`invoiceintelaffan01`)
- [x] Step 2: Storage Blob Data Contributor role
- [x] Step 3: API uses `DefaultAzureCredential`
- [x] Step 4: Azurite and unused packages removed
- [x] Step 5: clear 403 logging
- [x] Step 6: upload verified in Azure
- [x] Step 7: docs updated
- [x] 5-question quiz (2/5)

Then:
- [ ] Milestone 1: Containers
- [ ] Milestone 2: Ingestion pipeline
- [ ] Quiz: Service Bus and Event Grid traps
- [ ] Milestone 3: Data layer
- [ ] Mock 2 (65% or more)
- [ ] Milestone 4: RAG and Redis semantic cache
- [ ] Milestone 5: Events out
- [ ] Milestone 6: Secure
- [ ] Milestone 7: Observe
- [ ] Milestone 8: App Service and AKS, plus the portfolio finish
- [ ] Mock 3 (75% or more)
- [ ] Mock 4 (75% or more), then book the exam

## Milestone 0b, real Blob Storage (done 4 Dec 2026)

Switch the upload from Azurite to a real Storage account, passwordless.

1. Register the `Microsoft.Storage` resource provider (new subscription). Create `rg-invoiceintel-core` (uaenorth) and the storage account `invoiceintel<suffix>`:
   StorageV2, Standard_LRS, `--allow-shared-key-access false`, TLS 1.2 minimum, no public blob
   access.
2. Assign **my user** the **Storage Blob Data Contributor** role, scoped to the storage account.
   (Being subscription Owner is NOT enough. That's the data-plane vs management-plane trap.)
3. API: build `BlobServiceClient` from the account URI (`Storage:BlobUri`) +
   `DefaultAzureCredential`, and fail fast if the config is missing.
4. AppHost: remove Azurite. Remove unused packages.
5. Log a clear message on 403 (role missing, or not applied yet, which can take about 5 minutes).
6. Verify with
   `az storage blob list --account-name ... --container-name invoices --auth-mode login -o table`.
7. Update the README and `docs/upload-api-steps.md`.

Done when the upload works against real Azure with no keys anywhere, build and tests pass, and the
5-question quiz is done (storage RBAC, the DefaultAzureCredential chain, troubleshooting 403s).

## Cost rules (about $20/month)

- **Leave running** (pennies or free): Storage, Event Grid, Key Vault, App Configuration (Free
  tier), Cosmos DB (free tier: 1,000 RU/s, 25 GB), Document Intelligence F0, Functions (Flex
  Consumption), Container Apps (free grant), Service Bus **Basic** (queues only).
- **Turn on only when needed:** Service Bus **Standard** (needed for topics, about $10/month
  base), Azure Managed Redis (hours only), PostgreSQL Flexible B1ms (stop it when idle), Azure
  OpenAI (pay per token).
- Keep cheap services in `rg-invoiceintel-core`, and expensive ones in `rg-invoiceintel-temp`,
  which gets deleted after each session. Bicep makes rebuilding one command.
- The Azure budget is $15 with one alert at 75%. Add alerts at 50% and 90%.

## The course: milestones, quizzes and mocks

Each milestone is a set of features I build, a review of each step, and a 5-question quiz.

### Milestone 0: Setup
- Visual Studio 2026 (has the .NET 10 SDK) plus the **Azure development** workload. Docker Desktop
  (WSL 2). The Azure CLI (`az login`). A budget alert.
- Then Milestone 0b, real Blob Storage (above).

### Milestone 1: Containers (Domain 1)
- Fix the API Dockerfile so it copies only the projects it needs. Add a Worker Dockerfile.
  `docker build` / `docker run` locally.
- Bicep: ACR, Log Analytics, a Container Apps environment, the API container app.
- `az acr build` both images. Add an **ACR task with a base-image trigger**.
- Deploy API v2: **multiple revision mode**, traffic 80/20, then 100%.
- GitHub Actions: build, test, `az acr build`, `az containerapp update`.
- **Exam facts:** `az acr build` needs no local Docker. `import` copies existing images. `run` is
  for multi-step YAML. Traffic splitting needs multiple revision mode. The app pulls with AcrPull
  and a managed identity, not the admin user.

### Milestone 2: Ingestion pipeline (Domain 3, part of Domain 1)
- Event Grid system topic on Storage: `BlobCreated`, **subject begins with**
  `/blobServices/default/containers/invoices/`, **subject ends with** `.pdf`, plus a
  **dead-letter destination**.
- Isolated Function with an Event Grid trigger: Document Intelligence (F0), then send to the
  Service Bus queue `invoices-to-index`.
- Identity-based connections: `ServiceBus__fullyQualifiedNamespace` plus Data Sender/Receiver.
- Worker: `ServiceBusProcessor`. Poison messages go to the **dead-letter queue** (MaxDeliveryCount).
  Add a DLQ inspection endpoint.
- Container Apps: a **KEDA azure-servicebus scale rule** on the Worker, min 0, max 10.
- **Exam facts:** filter in Event Grid when events "must not reach" the handler. Without a
  dead-letter destination, events are dropped after the retries. CPU rules can't scale to zero.
  Use data-plane roles, not Contributor.

### Quiz: Service Bus and Event Grid traps (I've used these)
- 8 trap questions: the `$Default` TrueFilter, SQL vs correlation filters, sessions, duplicate
  detection, CloudEvents, custom topics, advanced filters.

### Milestone 3: Data layer (Domain 2)
- Cosmos container `chunks`: **hierarchical partition keys** `/tenantId` then `/invoiceId`, a
  vector policy plus a **diskANN** index, and `/embedding/*` **excluded** from the regular index.
- Worker: chunk, embed, upsert. Measure RU per write.
- Query: `ORDER BY VectorDistance(...)` with `WHERE c.tenantId = @t`, and check the RU charge.
- Container `chats`: per-tenant chat history. Explain why **Session** consistency fits.
- **PostgreSQL** with EF Core + Npgsql for the extracted fields, with a TenantId global query
  filter.
- **pgvector**: a "similar vendors / line items" endpoint. HNSW + `vector_cosine_ops`, `halfvec`,
  and connections through **PgBouncer on port 6432**.
- **Tenant isolation test:** prove tenant A can never get tenant B's invoices from Cosmos DB or
  PostgreSQL. Extend it to `POST /ask` and the Redis cache in Milestone 4.
- **Exam facts:** 20 GB per logical partition. A query with the partition key is cheap, and one
  without it searches every partition. 429 with enough RUs means a hot partition. Exclude big,
  unfiltered paths from indexing. Session gives read-your-own-writes. The operator class must
  match the operator. `vector` indexes up to 2,000 dims, `halfvec` up to 4,000.

### Mock 2: 25 questions, target 65% or more

### Milestone 4: RAG and a Redis semantic cache (Domain 2)
- `POST /ask`: embed the question, tenant-filtered vector search, Azure OpenAI, answer with cited
  invoices.
- Cache-aside: tenant-namespaced keys, `StringSetAsync` **with a TTL in one call** (atomic).
- Semantic cache: a RediSearch **vector index** on cached question embeddings. If KNN similarity is
  above 0.95, return the cached answer.
- A Cosmos **change feed processor** on `chunks` deletes a tenant's cache keys when their invoices
  change (lease container, unique instance names).
- Azure Managed Redis: the RediSearch module can **only be chosen at creation** (Enterprise
  cluster policy). Create it, test, delete it.

### Milestone 5: Events out (Domain 3)
- The Worker publishes `InvoiceIndexed` to the Service Bus **topic** `invoice-events` (needs
  Standard).
- Subscriptions: `all-invoices`, plus `high-value` with `SqlRuleFilter("amount > 10000")`.
  **Delete `$Default`.**
- A Function with a Service Bus trigger on `high-value` and a `[CosmosDBOutput]` on the return
  value writes a tenant alert document.
- An Event Grid **custom topic** with `InvoiceIntelligence.InvoiceProcessed` going to a tenant
  webhook, with retries and dead-lettering.
- An HTTP-trigger Function `GET /api/tenants/{id}/usage`, and a timer-trigger nightly cleanup.
  Deploy to Flex Consumption.

### Milestone 6: Secure (Domain 4)
- Managed identity everywhere, and zero connection strings.
- **Entra ID sign-in on the API:** take the tenant id from the token's claims and remove the
  temporary `X-Tenant-Id` header. A request without a valid token gets a 401.
- Key Vault: a per-tenant webhook signing secret. The app reads it with **Key Vault Secrets
  User**. App Service and Container Apps use Key Vault references.
- **Secret rotation:** `SecretNearExpiry` goes through Event Grid to a Function, which writes a new
  secret version. (Built-in auto-rotation covers keys, not secrets.)
- App Configuration: a **sentinel key** with `refreshAll: true`, and **feature flags**
  `SemanticCache` and `HybridSearch` with a per-tenant targeting filter.

### Milestone 7: Observe (Domain 4)
- Azure Monitor OpenTelemetry distro in the API and Worker. Add a custom `ActivitySource`
  `InvoiceIntelligence.Rag` (with `AddSource`!). Tenant id as a span tag.
- Trace one upload from the API through Blob, Function, Service Bus and Worker.
- KQL: p95 per operation, cache hit rate per tenant, ingestion latency, DLQ count, and a workbook.
- Save screenshots of the end-to-end trace and the workbook for the README.

### Milestone 8: App Service and AKS, built small (Domain 1)
- A tenant admin portal (a small Blazor Server app) as a **container on App Service**, pulling
  from ACR with a managed identity (`acrUseManagedIdentityCreds`), plus Key Vault references.
- `deploy/k8s/` manifests for the Worker on **Docker Desktop Kubernetes**. Troubleshoot with
  `logs --previous`, `describe` and `get endpoints`. Break the selector, then fix it. Use a
  ConfigMap and a Secret. Read up on AKS + ACR (`--attach-acr`). No real cluster.
- **Portfolio finish** (not on the exam, so it can wait until after it): a 2-minute demo video
  (upload an invoice, ask a question, show the cited answer). Add the video and the Milestone 7
  screenshots to the README. Update the README, `docs/architecture.md` and
  `docs/ai-200-roadmap.md`, which still describe the old 8-week plan or Azure SQL.

### Mock 3: 25 questions, target 75% or more
### Mock 4: full exam, 50 questions, 120 minutes, answers only at the end. Target 75% or more, then book.

## Trap sheet (every question I've missed, as a rule)

**Containers**
- `az acr build` builds without local Docker. `az acr import` copies existing images. `az acr
  run` is for multi-step YAML tasks.
- Traffic splitting needs **multiple** revision mode first. Single mode sends 100% to the new
  revision.
- **CPU and memory scale rules can't scale to zero.** Queue work uses a custom KEDA rule
  (`azure-servicebus` with queueName and messageCount) and min replicas 0. Container Apps doesn't
  use Azure Monitor autoscale.
- Service endpoints `<none>` means the **selector doesn't match the pod labels**.

**Data**
- Choose the partition key you filter on most. With it, the query goes to one partition. Without
  it, it searches every partition.
- A logical partition holds at most **20 GB**. Use hierarchical keys **only if** one value can
  exceed that. If every tenant is small, plain `/tenantId` is right.
- **429 with plenty of total RUs means a hot partition** (for example, a date key).
- Exclude big, never-filtered paths from indexing. `indexingMode: none` breaks queries.
- **Session** consistency gives read-your-own-writes, and it's the default. Strong costs about 2×
  on reads.
- Azure Managed Redis modules (RediSearch) can **only be chosen at creation**.
- pgvector `vector` indexes up to **2,000 dims** (HNSW and IVFFlat). Use `halfvec` for up to
  4,000.
- The operator class must match the operator: `<=>` cosine, `<->` L2, `<#>` inner product.

**Connect**
- "Must not reach the function" means filter in **Event Grid** (subject begins/ends with), not in
  code.
- Isolated worker: `[Function]`, `[CosmosDBOutput]` on the **return value**, no `out` parameters,
  no `IAsyncCollector`.
- Subscriptions start with a **`$Default` TrueFilter**. Delete it. Use SQL filters for `>` and
  correlation filters for equality only.

**Secure and monitor**
- `SubscriptionNotFound` when creating a resource in a new subscription usually means the
  **resource provider isn't registered** (for example, `Microsoft.Storage`).
- Storage **shared key access is allowed unless you turn it off**. RBAC roles don't disable the
  keys. Turning it off also blocks account and service SAS, but not user delegation SAS.
- `Cannot find user or service principal` when assigning a role: a personal (guest) account's
  sign-in name isn't its email. Assign by **object ID** instead.
- `DefaultAzureCredential` tries **managed identity before developer sign-ins**. If that hangs on a
  laptop, or it picks the wrong account, set `AZURE_TOKEN_CREDENTIALS` (no code change).
- If the app **must not** reach other containers, scope the role to the **container**. A role on the
  storage account covers every container in it.
- With **user-assigned** identities, set `AZURE_CLIENT_ID` to the identity's **client ID** so
  `DefaultAzureCredential` knows which one to use. Role assignments use the **object ID**.
- **Key Vault Reader and Contributor are management plane** and can't read secrets. Use Key Vault
  Secrets User and the other data-plane roles.
- Built-in auto-rotation covers **keys, not secrets**. Rotate secrets with `SecretNearExpiry`,
  Event Grid and a Function.
- App Configuration: watch one **sentinel key** with `refreshAll: true`, and change it last.
- OpenTelemetry: custom `ActivitySource`s need `AddSource("name")`, or the spans are null.
