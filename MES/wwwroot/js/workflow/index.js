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

function backToItems() {
    $('#wf-content-container').removeClass('show');
}

function loadMoreThread(page) {

    $.ajax({
        type: 'POST',
        url: '/Workflow/Index',
        data: { 'pageNumber': page, 'categoryRowId': $('#wf-main-menu a.active').data('category') },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $('#wf-sidebar-item-container .os-content').append(r);
            $('#wf-sidebar-item-container').data('page', parseInt(page) + 1);
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
    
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
        data: { 'pageNumber': 1, 'categoryRowId': clickedItem.data('category'), 'status': clickedItem.data('status') },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $('#wf-sidebar-item-container .os-content').html(r);
            $('#wf-sidebar-item-container').data('page', 1);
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
                    console.log(scrollInfo.ratio.y);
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
