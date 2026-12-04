using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using InvoiceIntelligence.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace InvoiceIntelligence.Infrastructure.Implementations
{
    public class InvoiceStorage : IInvoiceStorage   // public, so the Api can register it later
    {
        // The "invoices" cabinet. private = only this class uses it; readonly = set once, never replaced.
        private readonly BlobContainerClient _container;
        private readonly ILogger _logger;
        public InvoiceStorage(BlobServiceClient serviceClient , ILogger<InvoiceStorage> logger)   // the building comes in from outside
        {
            // Step 2: walk to the cabinet once and remember it
            _container = serviceClient.GetBlobContainerClient("invoices");
            _logger = logger;
        }

        public async Task<string> SaveAsync(Guid tenantId, Guid invoiceId, Stream content, string contentType, CancellationToken cancellationToken)
        {
            try
            {
                // A brand-new Blob Storage has no containers, so create it if it's missing
                await _container.CreateIfNotExistsAsync(cancellationToken: cancellationToken);

                // Step 1: write the label
                string blobName = $"{tenantId}/{invoiceId}.pdf";

                // Step 3: get the slot for that label (building → cabinet → file)
                BlobClient blob = _container.GetBlobClient(blobName);

                // Step 4: put the PDF in, and tell Azure it's a PDF
                var options = new BlobUploadOptions
                {
                    HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
                };
                await blob.UploadAsync(content, options, cancellationToken);

                // Step 5: give back the label
                return blobName;
            }
            catch (RequestFailedException ex) when (ex.Status == 403)
            {
                _logger.LogError(ex, "Blob access denied ({ErrorCode}). The Storage Blob Data Contributor role may be missing or may need a few minutes to apply.", ex.ErrorCode);
                throw;
            }
        }
    }
}