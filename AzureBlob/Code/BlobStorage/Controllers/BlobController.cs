using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Mvc;


namespace BlobStorage.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BlobController : ControllerBase
    {
       private readonly IConfiguration _configuration;
       public BlobController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpPost("BlobUpload")]
        public async Task<IActionResult> BlobUpload()
        {
            string connString = _configuration["BlobStorageConnectionString"];
            string blobContainer = _configuration["BlobContainer"];
            string fileUploadPath = _configuration["FileUploadPath"];

            var blobServiceClient = new BlobServiceClient(connString);
            var containerClient = blobServiceClient.GetBlobContainerClient(blobContainer);

            // Create container if it doesn't exist
            await containerClient.CreateIfNotExistsAsync();

            var blobClient = containerClient.GetBlobClient("sampleBlobFile.txt"); // blobClient refers to the particular file to be created in Blob caontainer

            // Upload
            using var stream = System.IO.File.OpenRead(fileUploadPath);
            await blobClient.UploadAsync(stream, overwrite: true);

            return Ok("File uploaded successfully");



        }



        [HttpPost("BlobDownload")]
        public async Task<IActionResult> BlobDownload()
        {
            string connString = _configuration["BlobStorageConnectionString"];
            string blobContainer = _configuration["BlobContainer"];
            string downloadPath = _configuration["FileDownloadPath"];


            var blobServiceClient = new BlobServiceClient(connString);
            var containerClient = blobServiceClient.GetBlobContainerClient(blobContainer);

         
            // blobClient here refers to the particular file to be downlaoded from Blob caontainer
            var blobClient = containerClient.GetBlobClient("sampleBlobFile.txt"); // specify the file name to be downloaded

            // Download
            var download = await blobClient.DownloadAsync();
            using var fileStream = System.IO.File.Create(downloadPath);
            await download.Value.Content.CopyToAsync(fileStream);
            return Ok("File downloaded successfully");

        }

    }
}
