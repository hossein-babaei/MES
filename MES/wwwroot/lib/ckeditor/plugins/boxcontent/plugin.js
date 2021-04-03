CKEDITOR.plugins.add('boxcontent', {
    requires: 'widget',

    icons: 'boxcontent',

    init: function (editor) {
        editor.widgets.add('boxcontent', {
            button: 'Create a box content',

            template:
                '<div class="boxcontent">' +
                    '<div class="uk-grid-collapse uk-transition-toggle uk-child-width-1-1 uk-child-width-1-2@m" data-uk-grid>'+
                        '<div>'+
                            '<div class="uk-inline">' +
                                '<div class="uk-cover-container"></div>'+
                            '</div>' +
                        '</div>' +
                        '<div>'+
                            '<div class="slide-cnt">'+
                                '<h5 class="uk-text-bold uk-text-uppercase uk-margin-remove"></h5>'+
                                '<div class="hb-h6"></div>'+
                                '<div class="hb-desc"></div>'+
                            '</div>'+
                        '</div>'+
                    '</div>'+
                '</div>',

            editables: {
                imageContainer: {
                    selector: '.uk-cover-container'
                },
                firstTitle: {
                    selector: 'h5',
                    allowedContent: 'span'
                },
                secondTitle: {
                    selector: '.hb-h6',
                    allowedContent: 'h6[*]'
                },
                description: {
                    selector: '.hb-desc',
                    allowedContent: 'p[*]'
                }
            },
            upcast: function (element) {
                return element.name == 'div' && element.hasClass('boxcontent');
            },
            dialog: 'boxcontent'
        });

        CKEDITOR.dialog.add('boxcontent', this.path + 'dialogs/boxcontent.js');
    }

});