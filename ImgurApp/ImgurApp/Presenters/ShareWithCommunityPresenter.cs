using ImgurAPI;
using ImgurAPI.Models.Params;
using ImgurApp.Contracts;
using System;
using System.Threading.Tasks;

namespace ImgurApp.Presenters
{
    internal class ShareWithCommunityPresenter : IShareWithCommunityPresenter
    {
        public async Task ImageShareWithCommunity(ShareWithCommunityParam param)
        {
            ImgurContext context = new ImgurContext();

            try
            {
                var response = await context.Gallery.ImageShareWithCommunity(param);
                Console.WriteLine($"{response.data}");
            }
            catch (Exception ex)
            {
                // Handle the exception as needed
                Console.WriteLine($"Error sharing image with community: {ex.Message}");
            }
        }
    }
}