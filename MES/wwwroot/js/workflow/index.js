function pageZoom(op) {
    let step = 10, max = 200, min = 50, currentValue = parseInt($('#wf-footer-tools #zoom-val').val());
    if (op == '+') {
        let nextValue = currentValue + step;
        if (nextValue <= max) {
            $('#wf-content .zoomable').css({
                'zoom': nextValue / 100,
                '-moz-transform': nextValue / 100,
                '-moz-transform-origin': '0 0'
            });
            $('#zoom-val').val(nextValue);
            $('#zoom-label').text(nextValue);
        }
    } else {
        let nextValue = currentValue - step;
        if (nextValue >= min) {
            $('#wf-content .zoomable').css({
                'zoom': nextValue / 100,
                '-moz-transform': nextValue / 100,
                '-moz-transform-origin': '0 0'
            });
            $('#zoom-val').val(nextValue);
            $('#zoom-label').text(nextValue);
        }
    }
}

function getMessageContent(t) {
    let tag = $(t);

    if (!tag.hasClass('loaded')) {
        $.ajax({
            type: 'POST',
            url: '/Workflow/GetMessageContent',
            data: { 'rowId': tag.data('row-id'), 'isUnread': tag.hasClass('unread') },
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $('#wf-content').html(r);
                $('#wf-footer-tools .total-count').text($('#wf-sidebar-item-container').data('total-item-count'));
                $('#wf-footer-tools .unread-count').text($('#workflow-message-quantity .badge-success').text());

                $('.wf-sidebar-item').removeClass('loaded');
                tag.addClass('loaded');
                if (tag.hasClass('unread'))
                    tag.removeClass('unread');
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
            }
        });

        if (!$('#wf-content-container').hasClass('show'))
            $('#wf-content-container').addClass('show');
    }
}

function deleteMessage(t) {
    let parent = $(t).parents('.wf-sidebar-item');
    $.ajax({
        type: 'DELETE',
        url: '/Workflow/DeleteWorkflowMessage',
        data: { 'rowId': parent.data('row-id') },
        dataType: 'json',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            notify(r.Message, r.Status);
            if (r.Status == 'success') {
                if (parent.hasClass('loaded'))
                    $('#wf-content').html('');
                parent.fadeOut(200);
                setTimeout(function () {
                    parent.remove();
                }, 201);

                $('#wf-sidebar-item-container').data('total-item-count', parseInt($('#wf-sidebar-item-container').data('total-item-count')) - 1);
            }
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

function backToItems() {
    $('#wf-content-container').removeClass('show');
}

function loadMoreThread(page) {

    let totalItemCount = $('#wf-sidebar-item-container').data('total-item-count'),
        totalItemLoaded = $('#wf-sidebar-item-container .wf-sidebar-item').length;

    if (totalItemCount > totalItemLoaded)
        $.ajax({
            type: 'POST',
            url: '/Workflow/Index',
            data: { 'pageNumber': page, 'categoryRowId': $('#wf-main-menu a.active').data('category'), 'status': $('.wf-sidebar-tab.active').data('status') },
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $('#wf-sidebar-item-container .os-content').append(r);
                $('#wf-sidebar-item-container').data('page', parseInt(page) + 1);

                $('#wf-sidebar-item-container').data('total-item-count', $('#total-item-count-input').val());
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
            }
        });

}

function sidebarSearch() {
    let keyword = $('#wf-sidebar-search-form input[name=keyword]').val(),
        type = $('#wf-sidebar-item-container').data('type');

    if ($.trim(keyword) == '' && type == 'search') {
        let firstFolder = $($('#wf-main-menu li')[0]).find('a'),
            firstTab = $($('.wf-sidebar-tab')[0]);

        $.ajax({
            type: 'POST',
            url: '/Workflow/Index',
            data: { 'pageNumber': 1, 'categoryRowId': firstFolder.data('category'), 'status': firstTab.data('status') },
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $('#wf-sidebar-item-container .os-content').html(r);
                $('#wf-sidebar-item-container').data('page', 1);
                $('#wf-sidebar-item-container').data('total-item-count', $('#total-item-count-input').val());

                $('#wf-main-menu a').removeClass('active');
                $('.wf-sidebar-tab').removeClass('active');

                firstFolder.addClass('active');
                firstTab.addClass('active');
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
            }
        });

    } else {
        if (type == 'normal')
            $('#wf-sidebar-item-container').data('page', 1);

        $.ajax({
            type: 'POST',
            url: '/Workflow/SidebarSearch',
            data:
            {
                'page': $('#wf-sidebar-item-container').data('page'),
                'categoryRowId': $('#wf-main-menu a.active').data('category'),
                'status': $('.wf-sidebar-tab.active').data('status'),
                'searchCategory': $('#wf-sidebar-search-form input[name=category]').val(),
                'keyword': keyword
            },
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $('#wf-sidebar-item-container .os-content').html(r);
                $('#wf-sidebar-item-container').data('page', 1);
                $('#wf-sidebar-item-container').data('total-item-count', $('#total-item-count-input').val());
                $('#wf-sidebar-item-container').data('type', 'search');
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
            }
        });
    }
}

$('#wf-main-menu a').click(function () {
    let clickedItem = $(this);
    $.ajax({
        type: 'POST',
        url: '/Workflow/Index',
        data: { 'pageNumber': 1, 'categoryRowId': clickedItem.data('category'), 'status': $('.wf-sidebar-tab.active').data('status') },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $('#wf-sidebar-item-container .os-content').html(r);
            $('#wf-sidebar-item-container').data('page', 1);
            $('#wf-sidebar-item-container').data('total-item-count', $('#total-item-count-input').val());
            $('#wf-main-menu a').removeClass('active');
            clickedItem.addClass('active');
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
});

$('.wf-sidebar-tab').click(function () {
    let clickedItem = $(this);

    $.ajax({
        type: 'POST',
        url: '/Workflow/Index',
        data: { 'pageNumber': 1, 'categoryRowId': $('#wf-main-menu a.active').data('category'), 'status': clickedItem.data('status') },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $('#wf-sidebar-item-container .os-content').html(r);
            $('#wf-sidebar-item-container').data('page', 1);
            $('#wf-sidebar-item-container').data('total-item-count', $('#total-item-count-input').val());
            $('.wf-sidebar-tab').removeClass('active');
            clickedItem.addClass('active');
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
});

$('#wf-sidebar-search-form').on('submit', function (e) {
    e.preventDefault();
    sidebarSearch();
});

$(function () {
    $('#wf-sidebar-item-container').overlayScrollbars(
        {
            overflowBehavior: {
                x: "none",
                y: "scroll"
            },
            scrollbars: {
                autoHide: "scroll",
                autoHideDelay: 800
            },
            callbacks: {
                onScroll: function () {
                    var scrollInfo = this.scroll();
                    if (scrollInfo.ratio.y === 1)
                        loadMoreThread($('#wf-sidebar-item-container').data('page'));
                }
            }
        });
    $('#wf-content').overlayScrollbars(
        {
            overflowBehavior: {
                x: "none",
                y: "scroll"
            },
            scrollbars: {
                autoHide: "scroll",
                autoHideDelay: 800
            }
        });
});
