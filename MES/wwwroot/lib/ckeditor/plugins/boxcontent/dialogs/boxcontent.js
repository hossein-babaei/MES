var imgUrl = '';
var altText = '';

CKEDITOR.dialog.add('boxcontent', function (editor) {
    return {
        title: 'افزودن عنوان',
        minWidth: 500,
        minHeight: 100,
        contents: [
            {
                id: 'tab1',
                label: "افزودن داده",
                elements: [
                    {
                        id: 'imageUrl',
                        type: 'text',
                        label: 'پیوند تصویر (تصویر را در گالری تصاویر بارگزاری کنید و لینک آن را در این قسمت قرار دهید)',
                        width: '100%',
                        validate: CKEDITOR.dialog.validate.notEmpty("پیوند تصویر را وارد کنید..."),
                        commit: function (widget) {
                            imgUrl = this.getValue();
                            widget.editables.imageContainer.setHtml('<canvas width="400" height="350"></canvas><img src="' + imgUrl + '" alt="' + altText + '" data-uk-cover />');
                        }
                    },
                    {
                        id: 'altTxt',
                        type: 'text',
                        label: 'متن جایگزین تصویر',
                        width: '100%',
                        validate: CKEDITOR.dialog.validate.notEmpty("متن جایگزین تصویر را وارد کنید..."),
                        commit: function (widget) {
                            altText = this.getValue();
                            widget.editables.imageContainer.setHtml('<canvas width="400" height="350"></canvas><img src="' + imgUrl + '" alt="' + altText + '" data-uk-cover />');
                        }
                    },
                    {
                        id: 'firstTitle',
                        type: 'text',
                        label: 'عنوان اصلی',
                        width: '100%',
                        validate: CKEDITOR.dialog.validate.notEmpty("عنوان اصلی تصویر را وارد کنید..."),
                        commit: function (widget) {
                            widget.editables.firstTitle.setHtml(this.getValue());
                        }
                    },
                    {
                        id: 'secondTitle',
                        type: 'text',
                        label: 'توضیح کوتاه',
                        width: '100%',
                        commit: function (widget) {
                            widget.editables.secondTitle.setHtml('<h6 class="uk-margin-small-top">' + this.getValue() +'</h6>');
                        }
                    },
                    {
                        id: 'description',
                        type: 'text',
                        label: 'توضیح بیشتر',
                        width: '100%',
                        commit: function (widget) {
                            widget.editables.description.setHtml('<p class="uk-margin-remove xs multi-line">' + this.getValue() +'</p>');
                        }
                    }
                ]
            }
        ]
    };
});