var grid;

function getCreate(action) {
    preloader();
    $.get(action, {}, function (r) {
        $('#create-modal').html(r);
        $('.select2-single').select2(
            {
                width: '100%',
                theme: 'bootstrap',
                dropdownParent: $('#create-modal')
            }
        );
    }, 'html').then(function () {
        preloader();
        parseValidator('#create-form');
        $('#create-modal').modal('show');
    });
}

function getEdit(action, id) {
    preloader();
    $.get(action, { 'id': id }, function (r) {
        $('#edit-modal').html(r);
        $('.select2-single').select2(
            {
                width: '100%',
                theme: 'bootstrap',
                dropdownParent: $('#edit-modal')
            }
        );
    }, 'html').then(function () {
        preloader();
        parseValidator('#edit-form');
        $('#edit-modal').modal('show');
    });
}

function editRow(e) {
    e.preventDefault();
    var tr = $(e.target).closest("tr");
    var data = this.dataItem(tr);
    getEdit($('#edit-url').val(), data.Id);
}

function resetFilter() {
    $('form.k-filter-menu button[type="reset"]').trigger('click');
}

function onDataBound(arg) {
    localStorage["system-function-grid-options"] = kendo.stringify(grid.getOptions());
}

//function onSorting(arg) {
//    localStorage["kendo-grid-options"] = kendo.stringify(grid.getOptions());
//}

//function onFiltering(arg) {
//    localStorage["kendo-grid-options"] = kendo.stringify(grid.getOptions());
//}

//function onPaging(arg) {
//    localStorage["kendo-grid-options"] = kendo.stringify(grid.getOptions());
//}

$(document).ready(function () {
    grid = $("#SystemFunctions").data("kendoGrid");
    var options = JSON.parse(localStorage["system-function-grid-options"]);
    var originalOptions = grid.getOptions();
    if (options) {
        var editClick = originalOptions.columns[7].command[0].click;
        options.columns[7].command[0].click = editClick;
        var hasHelpTemplate = originalOptions.columns[5].template;
        options.columns[5].template = hasHelpTemplate;
        var helpLastEditTemplate = originalOptions.columns[6].template;
        options.columns[6].template = helpLastEditTemplate;


        grid.setOptions(options);
    }
   
});