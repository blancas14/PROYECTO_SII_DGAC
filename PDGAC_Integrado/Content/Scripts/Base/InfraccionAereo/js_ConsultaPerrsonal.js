function toDate(value) {
    var dateRegExp = /^\/Date\((.*?)\)\/$/;
    var date = dateRegExp.exec(value);
    return new Date(parseInt(date[1]));
}

var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#gridPersonal").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XID_PERSONAL_AERONAUTICO", hidden: true },
            { field: "DESC_TIPO_DOCUMENTO", title: "Tipo Doc." },
            { field: "NUMERO_DOCUMENTO", title: "Nº Documento" },
            { field: "NOMBRE_COMPLETO", title: "Persona" },
            { field: "XFECHA_NACIMIENTO", title: "Fec. de Nac" },
            { field: "DESC_TIPO_GENERO", title: "Sexo" },
            { field: "FLG_ESTADO", title: "Activo?", template: '<input type="checkbox" #= FLG_ESTADO ? "checked=checked" : "" # disabled="disabled" ></input>' }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/PersonalAeronautico/ListarPersonalAeronautico",
                        type: "POST",
                        data: function () {
                            return {
                                ID_TIPO_DOCUMENTO: $('#ID_TIPO_DOCUMENTO').val(),
                                NUMERO_DOCUMENTO: $('#NUMERO_DOCUMENTO_PER').val(),
                                APELLIDOS: $("#APELLIDOS_PER").val(),
                                NOMBRE_COMPLETO: $('#NOMBRE_COMPLETO_PER').val(),
                                ID_PERSONA_JURIDICA: $('#ID_PERSONA_JURIDICA').val(),
                                ID_TIPO_FUNCION: $('#ID_TIPO_FUNCION').val()
                            };
                        }
                    }
                },
                schema: {
                    data: "DATA",
                    total: "TOTAL",
                    model: { id: "XID_PERSONAL_AERONAUTICO" }
                },
                serverPaging: true
            },
            columns: columnOptions,
            selectable: true,
            pageable: {
                pageSize: 10,
                refresh: true,
                messages: {
                    refresh: "Actualizar la ventana."
                }
            }
        };

        grid.kendoGrid(gridOptions).delegate("tbody>tr", "dblclick", function (e) {
            var row = e.currentTarget;
            var selectedItem = grid.data("kendoGrid").dataItem(row);

            //console.log(selectedItem);

            var nombre_personal_infractor = selectedItem.NOMBRE_COMPLETO;
            var id_personal_infractor = selectedItem.XID_PERSONAL_AERONAUTICO;
            var ndoc_infractor = selectedItem.NUMERO_DOCUMENTO;

            //console.log(nombre_personal_solicitante);

            $("#XID_PERSONAL_AERONAUTICO").val(id_personal_infractor);
            $("#TXT_DOCUMENTO_INFRACTOR").val(ndoc_infractor);
            $("#TXT_NOMBRE_INFRACTOR").val(nombre_personal_infractor);

            _SelectCategoria(id_personal_infractor);
            /*
            $.ajax({
                dataType: "json",
                url: "/InfraccionAereo/EvaluaCategoriaPersonal",
                data: {
                    XID_PERSONAL: id_personal_infractor
                },
                success: function (data) {
                    var categoria = data;

                    $("#TXT_CONDICION_INFRACTOR").val(categoria);

                }
            });
            */
            

            $("#contenedor2").modal('hide');
        });
    };

    var refresh = function () {
        var grid = $("#gridPersonal>div");

        if (grid.length < 1) {
            return;
        }

        grid.data("kendoGrid").dataSource.page(1);
        grid.data("kendoGrid").dataSource.read();
    };

    return {
        Initialize: initialize,
        Refresh: refresh
    }
}();





$(document).ready(function () {

    cargarGridPersonal();

    

    $("#ID_TIPO_DOCUMENTO").css("width", "100%").kendoComboBox();
    $("#ID_PERSONA_JURIDICA").css("width", "100%").kendoComboBox();
    $("#ID_TIPO_FUNCION").css("width", "100%").kendoComboBox();


});


$("#btnBuscarPersonal").click(function (e) {
    cargarGridPersonal();
});

function cargarGridPersonal() {

    ajaxGrid.Initialize();

}