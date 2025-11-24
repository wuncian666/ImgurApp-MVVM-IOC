using ImgurAPI.Models.Params;
using System.Threading.Tasks;

namespace ImgurApp.Contracts
{
    public interface IShareWithCommunityPresenter
    {
        Task ImageShareWithCommunity(ShareWithCommunityParam param);
    }
}