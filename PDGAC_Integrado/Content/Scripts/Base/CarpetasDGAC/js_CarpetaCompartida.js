$(document).ready(function () {


    cargarCompartidos();

    $("#addColaborador").click(function () {
        if ($('#FULLNAME_PERSONA_NATURAL').val() == "") {
            bootbox.alert("Debe ingresar el nombre del colaborador");
        }
        else if ($('#txtIdPersonaNatural').val() == "") {
            bootbox.alert("El colaborador ingresado no existe!!!");

        }
        else {
            var grid = $("#gridCompartidos").data("kendoGrid").dataSource.data();
            var cont = 0;
            var conta = 0;
            $.each(grid, function (index, item) {
                if ($.trim(item.ID_PERSONA_NATURAL) == $.trim($("#txtIdPersonaNatural").val())) {
                    cont = cont + 1;
                }
            });

            if (cont > 0) {
                bootbox.alert("El colaborador ya esta agregado");
            }
            else {
                
                $("#gridCompartidos")
                        .data("kendoGrid")
                        .dataSource
                        .insert({
                            XID_CARPETA_COMPARTIDA: "",
                            ID_PERSONA_NATURAL: $("#txtIdPersonaNatural").val(),
                            FULLNAME_PERSONA_NATURAL: $("#txtNombres").val(),
                            LOGIN: $("#txtLogin").val()
                        });

                $("#txtIdPersonaNatural").val('');
                $("#txtNombres").val('');
                $("#txtLogin").val('');
                

            }
        }
    });

    $("#GuardarCompartido").click(function ()
    {
        SaveColaborador();
    });

    $("#gridCompartidos").on("click", ".k-grid-EliminarCompartido", function (e) {
        e.preventDefault();
        var grid = $("#gridCompartidos").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        bootbox.confirm("¿Desea dejar de compartir la carpeta al usuario " + dataItem.FULLNAME_PERSONA_NATURAL + " ?", function (res) {
            if (res) {

                
                var T_GEND_CARPETA_COMPARTIDA = {
                    XID_CARPETA_COMPARTIDA: dataItem.XID_CARPETA_COMPARTIDA,
                    ID_PERSONA_NATURAL: dataItem.ID_PERSONA_NATURAL,
                    XID_CARPETA_DGAC: $("#XID_CARPETA_DGAC").val()
                }

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/CarpetasDGAC/EliminarCompartidos',
                    type: 'POST',
                    data: JSON.stringify({ objCompartidos: T_GEND_CARPETA_COMPARTIDA }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorColaborador", "ulListaErrorColaborador", data.errores);
                        } else {
                            $('#gridCompartidos').data('kendoGrid').dataSource.read();
                            $('#gridCompartidos').data('kendoGrid').refresh();
                        }

                        desbloqObject();

                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    console.log("Request Failed: " + err);
                    desbloqObject();
                });

            }
        });

    });

});

function cargarCompartidos() {

    $("#gridCompartidos").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/CarpetasDGAC/ListarCompartidos",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_CARPETA_DGAC').val() });
            }
        },
        schema: {
            data: "l_COMPARTIDO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_CARPETA_COMPARTIDA: { type: "string" },
                    ID_PERSONA_NATURAL: { type: "string" },
                    LOGIN: { type: "string" },
                    FULLNAME_PERSONA_NATURAL: { type: "string" }

                }
            }
        }

    });

    var grid = $("#gridCompartidos").kendoGrid({

        dataSource: dataSource,
        selectable: true,
        columns: [
            {
                field: "XID_CARPETA_COMPARTIDA",
                title: "XID_CARPETA_COMPARTIDA",
                hidden: true
            }, {
                field: "ID_PERSONA_NATURAL",
                title: "ID_PERSONA_NATURAL",
                hidden: true
            }, {
                field: "FULLNAME_PERSONA_NATURAL",
                title: "NOMBRES",
                flex: 1
            }, {
                field: "LOGIN",
                title: "USUARIO",
                flex: 1
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +                            
                            "<a class='btn btn-primary btn-xs k-grid-EliminarCompartido' data-toggle='tooltip' data-placement='bottom' title='Descompartir Carpeta'><span class='glyphicon glyphicon-trash'></span></a> " +
                            "</div>",
                width: 100
            }
            ]
    }).data("kendoGrid");

}

$('#FULLNAME_PERSONA_NATURAL').typeahead({
    source: function (query, process) {
        return $.getJSON(
            '/CarpetasDGAC/ListarPersonal',
            { In_Criterio: query },
            function (data) {
                var dato = [];                
                $.each(data.l_Autocomplete, function (index, item) {
                    dato.push({
                        NOMBRES: item.NOMBRES,
                        ID_PERSONA_NATURAL: item.ID_PERSONA_NATURAL,
                        USUARIO: item.USUARIO
                    });
                });
                return process(dato);

            });
    },
    displayText: function (item) { return item.NOMBRES; },
    updater: function (item) {
                
        $("#txtIdPersonaNatural").val(item.ID_PERSONA_NATURAL);
        $("#txtNombres").val(item.NOMBRES);
        $("#txtLogin").val(item.USUARIO);
        return item.NOMBRES;


    }
});

function SaveColaborador() {
    var cont = 0;
    var dataGridInspector = $("#gridCompartidos").data("kendoGrid").dataSource.data();

    $.each(dataGridInspector, function (index, item) {
        cont++;
    });

    if (cont == 0) {
        bootbox.alert("Debe ingresar un colaborador a la tabla!!");
    }
    else {
        
        bootbox.confirm("¿Está seguro de compartir el archivo a los colaboradores mostrados en la tabla?", function (res) {
            if (res) {


                var ListColaborador = [];
                var gridColaborador = $("#gridCompartidos").data("kendoGrid").dataSource.data();

                $.each(gridColaborador, function (index, item) {

                    var T_GEND_CARPETA_COMPARTIDA = {
                        XID_CARPETA_COMPARTIDA: item.XID_CARPETA_COMPARTIDA,
                        ID_PERSONA_NATURAL: item.ID_PERSONA_NATURAL,
                        OBSERVACION: $("#OBSERVACION").val(),
                        XID_CARPETA_DGAC: $("#XID_CARPETA_DGAC").val()
                    }

                    ListColaborador.push(T_GEND_CARPETA_COMPARTIDA);
                });
                console.log(ListColaborador);

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/CarpetasDGAC/SaveColaborador',
                    type: 'POST',
                    data: JSON.stringify({ Index: $("#XID_CARPETA_DGAC").val(), objCompartidos: ListColaborador }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorColaborador", "ulListaErrorColaborador", data.errores);
                        } else {
                                                        
                            $("#contenedor").modal('hide');
                            
                        }

                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    console.log("Request Failed: " + err);
                    desbloqObject();
                });


            }
        });
    }
}

