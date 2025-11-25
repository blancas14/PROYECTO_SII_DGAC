function EliminarRequisito(Id) {

    var ruta2 = '@Url.Action("EliminarRequisito", "Requisito", new { IdRequisito = 10 })';
    bootbox.confirm("¿Esta seguro de eliminar el Requisito?", function (result) {
        if (result) {
            $.getJSON(globalRutaServidor + "Requisito/EliminarRequisito", { IdRequisito: Id }, function (data) {
                if (data == "1") {
                    $("form:last").submit();
                }
                else {
                    alert(data.split("|")[1]);
                }
            });
        }
    });
}