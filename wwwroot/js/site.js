// Funçõpes em java Scrip

$(document).ready(function ()
{
    getDataTable('#table-usuarios');
    getDataTable('#table-contatos');
})
function getDataTable(id) {
    new DataTable(id,
        {
            language: {
                url: 'https://cdn.datatables.net/plug-ins/3.1.4/i18n/pt-PT.json'
            }
            });
}

$('.close-alert').click(function () {
    $('.alert').hide('hide')
});