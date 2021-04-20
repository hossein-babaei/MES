function loadChildren(id, t) {
    preloader();
    const url = $(t).parents('.container-fluid').data('get-children-url');
    $.get(url, { 'id': id }, function (r) {
        //var nav = '';
        //$.each(r, function (i, v) {
        //    if ($.trim(v.Url) != '') {
        //        nav += '<li class="list-group-item"><a href="' + v.Url + '">' + v.Title + '</a></li>';
        //    } else {
        //        nav += '<li class="list-group-item"><a href="/NavigationMap/List/' + v.RowId + '">' + v.Title + '</a></li>';
        //    }
        //});
        $(t).parent().html(r);
    }, 'html').then(function () {
        preloader();
    });
}