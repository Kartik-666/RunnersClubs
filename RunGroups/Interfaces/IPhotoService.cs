using CloudinaryDotNet.Actions;

namespace RunGroups.Interfaces
{
    public interface IPhotoService
    {
        Task<ImageUploadResult> AddPhotoAsync(IFormFile file);
        Task<DeletionResult> DeletePhotoAsync(IFormFile file);
        Task<ImageUploadResult> UploadPhotoAsync(IFormFile file);

    }
}
