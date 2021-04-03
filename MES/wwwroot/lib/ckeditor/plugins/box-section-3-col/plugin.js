CKEDITOR.plugins.add('box-section-3-col', {
    requires: 'widget',

    icons: 'box-section-3-col',

    init: function (editor) {
        editor.widgets.add('box-section-3-col', {
            button: 'Create a 3 column grid for content box',

            template:
                '<div class="box-section-3-col uk-margin-medium-bottom uk-position-relative">' +
                    '<h2 class="uk-h3 uk-text-bold uk-text-uppercase"></h2>' +
                    '<div class="uk-grid-medium uk-child-width-1-1 uk-child-width-1-2@s uk-child-width-1-3@m uk-flex-center hb" data-uk-grid></div>' +
                '</div>',

            editables: {
                title: {
                    selector: '.uk-h3',
                    allowedContent: 'span'
                },
                content: {
                    selector: '.hb'
                }
            },
            upcast: function (element) {
                return element.name == 'div' && element.hasClass('box-section-3-col');
            },
            dialog: 'box-section-3-col'
        });

        CKEDITOR.dialog.add('box-section-3-col', this.path + 'dialogs/box-section-3-col.js');
    }

});