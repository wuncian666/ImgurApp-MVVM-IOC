using ImgurAPI.Models;
using ImgurAPI.Models.Params;
using ImgurApp.Components.ImageItemComponent;
using ImgurApp.Contracts;
using ImgurApp.Models;
using ImgurApp.Presenters;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ImgurApp.Forms
{
    public partial class ImageUploadForm : Form, IAlbumsView
    {
        private readonly IAlbumsPresenter _albumsPresenter;
        private readonly IAlbumCreationPresenter _albumCreationPresenter;
        private readonly IShareWithCommunityPresenter _shareWithCommunityPresenter;
        private readonly List<ImageUploadModel> _images;

        public ImageUploadForm(ImageUploadModel image)
        {
            InitializeComponent();

            this.titleBox.Text = image.data.title;
            this._images = new List<ImageUploadModel> { image };

            this._albumsPresenter = new AlbumsPresenter(this);
            this._albumsPresenter.GetAlbumsAsync();

            this._albumCreationPresenter = new AlbumCreationPresenter();
            this._shareWithCommunityPresenter = new ShareWithCommunityPresenter();

            var item = new ImageItemModel()
            {
                id = image.data.id,
                link = image.data.link,
                title = image.data.title,
                description = image.data.description,
            };
            this.imageContainer.Controls.Add(new ImageItemComponent(item));
        }

        public void AlbumsLoaded(AlbumsModel.Datum[] response)
        {
            this.AlbumComboBox.DataSource = response.Select(x => new KeyValueModel(x.title, x.id));
            this.AlbumComboBox.DisplayMember = "Key";
            this.AlbumComboBox.ValueMember = "Value";
        }

        public void AlbumsWithVoteLoaded(List<AlbumsModelWithVote> response)
        {
            // do nothing
        }

        private void UploadBtn_Click(object sender, System.EventArgs e)
        {
            this.AddImagesToAlbum();

            this.ShareWithCommunity();
        }

        private void AddImagesToAlbum()
        {
            var albumId = uploadToAlbumRadioButton.Checked ?
                this.AlbumComboBox.SelectedValue.ToString() : null;

            var ids = this._images.Select(x => x.data.id).ToArray();
            var deleteHashes = this._images.Select(x => x.data.deletehash).ToArray();
            AlbumCreationParam param = new AlbumCreationParam(ids)
            {
                DeleteHashes = deleteHashes,
                Title = this.titleBox.Text
            };
            this._albumCreationPresenter.CreateAlbumAsync(albumId, param);
        }

        private void ShareWithCommunity()
        {
            if (!shareWithCommunityCheckBox.Checked) return;

            var id = this._images[0].data.id;
            var shareParam = new ShareWithCommunityParam()
            {
                IdHash = id,
                Title = this.titleBox.Text,
            };
            this._shareWithCommunityPresenter.ImageShareWithCommunity(shareParam);
        }
    }
}