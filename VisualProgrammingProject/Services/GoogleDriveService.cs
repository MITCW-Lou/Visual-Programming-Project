
using System;
using System.IO;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;

namespace VisualProgrammingProject.Services
{
    public class GoogleDriveService
    {
        private readonly string credentialsPath;
        private readonly string folderId;

        public GoogleDriveService(
            string credentialsPath,
            string folderId)
        {
            this.credentialsPath = credentialsPath;
            this.folderId = folderId;
        }

        public async Task<string> UploadPdfAsync(string filePath)
        {
            if (string.IsNullOrWhiteSpace(credentialsPath))
                throw new Exception("Chua cau hinh duong dan credentials.json.");

            if (string.IsNullOrWhiteSpace(folderId))
                throw new Exception("Chua cau hinh Google Drive Folder ID.");

            if (!System.IO.File.Exists(credentialsPath))
                throw new FileNotFoundException(
                    "Khong tim thay credentials.json.",
                    credentialsPath
                );

            if (!System.IO.File.Exists(filePath))
                throw new FileNotFoundException(
                    "Khong tim thay file PDF.",
                    filePath
                );

            UserCredential credential;

            using (var stream = new FileStream(
                credentialsPath,
                FileMode.Open,
                FileAccess.Read))
            {
                credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.FromStream(stream).Secrets,
                    new[] { DriveService.Scope.DriveFile },
                    "user",
                    System.Threading.CancellationToken.None,
                    new FileDataStore("GoogleDriveToken", true)
                );
            }

            var service = new DriveService(
                new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "Smart Boarding House"
                }
            );

            var fileMetadata = new Google.Apis.Drive.v3.Data.File
            {
                Name = Path.GetFileName(filePath),
                Parents = new[] { folderId }
            };

            Google.Apis.Drive.v3.Data.File uploadedFile;

            using (var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read))
            {
                var request = service.Files.Create(
                    fileMetadata,
                    stream,
                    "application/pdf"
                );

                request.Fields = "id,name,webViewLink";

                await request.UploadAsync();

                uploadedFile = request.ResponseBody;
            }

            if (uploadedFile == null || string.IsNullOrWhiteSpace(uploadedFile.Id))
                throw new Exception("Upload PDF len Google Drive that bai.");

            if (string.IsNullOrWhiteSpace(uploadedFile.WebViewLink))
            {
                var getRequest = service.Files.Get(uploadedFile.Id);
                getRequest.Fields = "id,name,webViewLink";
                uploadedFile = await getRequest.ExecuteAsync();
            }

            if (string.IsNullOrWhiteSpace(uploadedFile.WebViewLink))
                throw new Exception("Khong lay duoc duong dan xem PDF.");

            return uploadedFile.WebViewLink;
        }
    }
}
