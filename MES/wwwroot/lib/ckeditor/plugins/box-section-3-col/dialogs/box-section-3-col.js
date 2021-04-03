CKEDITOR.dialog.add('box-section-3-col', function (editor) {
    return {
        title: 'افزودن عنوان',
        minWidth: 200,
        minHeight: 100,
        contents: [
            {
                id: 'tab1',
                label: "افزودن عنوان",
                elements: [
                    {
                        id: 'title',
                        type: 'text',
                        label: 'عنوان',
                        width: '100%',
                        validate: CKEDITOR.dialog.validate.notEmpty("عنوان را وارد کنید..."),
                        commit: function (widget) {
                            widget.editables.title.setHtml(this.getValue());
                            widget.editables.content.setHtml('');
                        }
                    }
                ]
            }
        ]
    };
});