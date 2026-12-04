# Week 1 — Upload API: step-by-step

> Your first build slice: a PDF uploaded through the API lands in Blob Storage.
> Run it **on your laptop against a real Azure Storage account** (costs pennies). You write all the
> code — each step says *what to do* and *done when*; bring the code back for review when a step says so.

**Scope:** upload only. No OCR, no database, no queue, no auth yet.

**Where things live:**
- `InvoiceIntelligence.Core` — the storage interface (abstraction).
- `InvoiceIntelligence.Infrastructure` — the Blob storage implementation.
- `InvoiceIntelligence.Api` — the upload endpoint + DI registration.

---

## Step 0 — Before you start (prerequisites)

- [ ] Install the Azure CLI and sign in with `az login`.
- [ ] Create a storage account with shared key access and public blob access turned off.
- [ ] Give your user the **Storage Blob Data Contributor** role on that storage account.
- [ ] Confirm the solution still builds: `dotnet build`.

**Done when:** you can list the account's containers with your own sign-in, without a key.

---

## Step 1 — Add the Blob packages (Infrastructure)

- [ ] Add to `InvoiceIntelligence.Infrastructure`:
      `Azure.Storage.Blobs` and `Microsoft.Extensions.Azure`.

**Do:** `dotnet add src/InvoiceIntelligence.Infrastructure package Azure.Storage.Blobs` (and the same for `Microsoft.Extensions.Azure`).

**Done when:** `dotnet build` still succeeds with the packages referenced.

---

## Step 2 — Define the storage abstraction (Core)

- [ ] In `Core`, create an interface — e.g. `IInvoiceStorage` — with one method that takes the
      file stream, content type, tenant id, and original file name, and returns a blob reference
      (the blob name or URI).

**Why:** the API depends on this interface, not on the Azure SDK. Keeps Core clean and lets you
swap in a fake for tests.

**Done when:** the interface compiles in Core. (No implementation yet.)

> Bring to Claude for review: the interface shape (what it takes/returns).

---

## Step 3 — Implement the storage service (Infrastructure)

- [ ] Create a class implementing `IInvoiceStorage` that:
  - holds a `BlobServiceClient` (injected),
  - gets (or creates) the container,
  - builds the blob name as **`{tenantId}/{guid}.pdf`** (tenant-scoped path — do this now so
    isolation isn't a retrofit),
  - uploads the incoming **stream** to the blob,
  - stores the original file name as blob **metadata**,
  - returns the blob reference.

**Watch out:**
- Stream straight through — don't read the whole PDF into memory.
- Don't trust the client's filename; generate the blob name yourself (GUID).

**Done when:** the class compiles and implements the interface.

> Bring to Claude for review: streaming, container handling, blob naming.

---

## Step 4 — Register the clients in DI (Api)

- [ ] In the API's startup, register the `BlobServiceClient` (use `AddAzureClients` from
      `Microsoft.Extensions.Azure`) with the storage account's **URI**, not a connection string.
- [ ] Register your `IInvoiceStorage` → implementation.

**Note:** `AddAzureClients` uses `DefaultAzureCredential` by default, so the same code uses your own
sign-in on your laptop and a managed identity in Azure.

**Done when:** the app starts without DI errors.

---

## Step 5 — Create the upload endpoint (Api)

- [ ] Add a `POST` endpoint (controller or minimal API) that accepts **`multipart/form-data`**
      with an `IFormFile`.
- [ ] For this slice, take the `tenantId` from a header or route param (auth comes later).
- [ ] Validate: content type is `application/pdf`, and enforce a **max file size**.
- [ ] Call `IInvoiceStorage.UploadAsync(...)` with `file.OpenReadStream()`.
- [ ] Return **`201 Created`** with the blob reference.

**Done when:** the endpoint builds and shows up in Swagger / the `.http` file.

> Bring to Claude for review: the endpoint — validation, model binding, status codes.

---

## Step 6 — Configure the connection (Api)

- [ ] Put the account's blob endpoint in `appsettings.Development.json` as `Storage:BlobUri`. It's only
      an address, not a secret.
- [ ] Read it in the DI registration, and stop the app with a clear error if it's missing.
- [ ] In `launchSettings.json`, set `AZURE_TOKEN_CREDENTIALS` to `AzureCliCredential`, so your laptop
      uses your Azure CLI sign-in.

**Done when:** there's no key or connection string anywhere in the repo.

---

## Step 7 — Test it end to end

- [ ] Run the API (`dotnet run --project src/InvoiceIntelligence.Api`, or via the Aspire AppHost).
- [ ] Upload a real PDF — use the API project's `.http` file, or:
      `curl -F "file=@invoice.pdf" -H "X-Tenant-Id: 11111111-1111-1111-1111-111111111111" http://localhost:5243/invoices`
- [ ] Confirm in the **Azure portal** or with `az storage blob list` that the blob appears at
      `{tenantId}/{invoiceId}.pdf`.
- [ ] Try a non-PDF and an oversized file — confirm they're rejected.

**Done when:** a PDF lands in the right tenant path and bad uploads are rejected.

---

## Step 8 — Commit the slice

- [ ] Commit with a clear message (e.g. `Add PDF upload-to-Blob endpoint`).
- [ ] Push.

**Done when:** the slice is on GitHub and the build is green.

---

## Definition of done for Week 1 (this slice)

A PDF uploaded through the API is stored in Blob at a **tenant-scoped path**, with validation,
and no secrets in source. It runs on your laptop with your own sign-in, and the same code can run in
Azure with a managed identity.

## What's next (not now)

Week 1 continues with the **Dockerfile → ACR → Container Apps → CI/CD** deploy (see
[ai-200-roadmap.md](ai-200-roadmap.md), Phase 1). The upload endpoint becomes the first node of the
ingestion pipeline (Blob → Event Grid → Function) in Phase 3.

## AI-200 tie-in

This slice touches **Blob Storage** (Section 3 prep) and sets up the container/deploy work in
**Section 1**. See the roadmap for the full mapping.
