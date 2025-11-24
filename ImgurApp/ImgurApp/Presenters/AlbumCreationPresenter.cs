using ImgurAPI.Models.Params;
using ImgurApp.Contracts;
using System.Threading.Tasks;

namespace ImgurApp.Presenters
{
    internal class AlbumCreationPresenter : IAlbumCreationPresenter
    {
        private readonly ImgurAPI.ImgurContext _context;

        public AlbumCreationPresenter()
        {
            this._context = new ImgurAPI.ImgurContext();
        }

        public async Task CreateAlbumAsync(string albumId, AlbumCreationParam param)
        {
            if (albumId == null)
            {
                albumId = (await _context.Album.CreateNewAlbum(param)).data.id;
            }

            await _context.Album.AddImageToAnAlbum(albumId, param.Ids, param.DeleteHashes);
        }
    }
}