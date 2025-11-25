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
                if (validaPermiso()) {
                    var T_GEND_CARPETA_COMPARTIDA = {
                        XID_CARPETA_COMPARTIDA: "",
                        ID_PERSONA_NATURAL: $("#txtIdPersonaNatural").val(),
                        XID_CARPETA_DGAC: $("#XID_CARPETA_DGAC").val()
                    }
                    //console.log(T_GEND_CARPETA_COMPARTIDA);

                    var lPermiso = [];

                    $('input[name*="chkPermiso[]"]').each(function () {
                        if ($(this).is(':checked')) {

                            var idx = $(this).val();

                            lPermiso.push(idx);
                        }
                    });
                    console.log(lPermiso);

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/CarpetasProyecto/SaveColaborador',
                        type: 'POST',
                        data: JSON.stringify({ Index: $("#XID_CARPETA_DGAC").val(), objCompartidos: T_GEND_CARPETA_COMPARTIDA, l_Permiso: lPermiso }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorColaborador", "ulListaErrorColaborador", data.errores);
                            } else {

                                $("#FULLNAME_PERSONA_NATURAL").val('');
                                $("#txtIdPersonaNatural").val('');
                                $("#txtNombres").val('');
                                $("#txtLogin").val('');
                                cargarCompartidos();

                            }

                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        console.log("Request Failed: " + err);
                        desbloqObject();
                    });
                }

            }
        }
    });

    $("#GuardarCompartido").click(function () {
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
                    url: '/CarpetasProyecto/EliminarCompartidos',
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
                url: "/CarpetasProyecto/ListarCompartidos",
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
                    FULLNAME_PERSONA_NATURAL: { type: "string" },
                    FLG_REGISTRAR: { type: "string" },
                    FLG_BORRAR: { type: "string" },
                    FLG_DESCARGAR: { type: "string" }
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
                width: 150
            }, {
                field: "FLG_REGISTRAR",
                title: "FLG_REGISTRAR",
                hidden: true
            }, {
                field: "FLG_BORRAR",
                title: "FLG_BORRAR",
                hidden: true
            }, {
                field: "FLG_DESCARGAR",
                title: "FLG_DESCARGAR",
                hidden: true
            }, {
                title: "<div align=center>PERMISOS</div>",
                template: "<div align=center> " +
                          "# if (FLG_REGISTRAR != 0) {# <a class='btn btn-success btn-xs k-grid-Registrar' data-toggle='tooltip' data-placement='bottom' title='Registrar'><span class='glyphicon glyphicon-pencil'></span></a> #} #" +
                          "# if (FLG_BORRAR != 0) {# <a class='btn btn-danger btn-xs k-grid-Borrar' data-toggle='tooltip' data-placement='bottom' title='Borrar'><span class='glyphicon glyphicon-remove'></span></a> #} #" +
                          "# if (FLG_DESCARGAR != 0) {# <a class='btn btn-primary btn-xs k-grid-Descargar' data-toggle='tooltip' data-placement=bottom title='Descargar'><span class='glyphicon glyphicon-download-alt'></span></a>  #} #" +
                          "</div>",
                width: 120
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-danger btn-xs k-grid-EliminarCompartido' data-toggle='tooltip' data-placement='bottom' title='Dejar de compartir carpeta'><span class='glyphicon glyphicon-trash'></span></a> " +
                            "</div>",
                width: 100
            }
        ]
    }).data("kendoGrid");

}

$('#FULLNAME_PERSONA_NATURAL').typeahead({
    source: function (query, process) {
        return $.getJSON(
            '/CarpetasProyecto/ListarPersonal',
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
                    url: '/CarpetasProyecto/SaveColaborador',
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

function validaPermiso() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    var list = [];
    $('input[name*="chkPermiso"]').each(function () {
        if ($(this).is(':checked')) {
            list.push($(this).val());
        }
    });

    if (list.length == 0) {
        flg = false;
        objData.push({ "chkPermiso": [{ ErrorMessage: "Debe seleccionar al menos un permiso" }] })

    }

    if (flg) {
        $("#divErrorColaborador").hide();
    }
    else {
        $("#divErrorColaborador").html('<strong>No se puede grabar</strong><ul id="ulListaErrorColaborador"></ul>');
        errorAddJS("divErrorColaborador", "ulListaErrorColaborador", objData)
    }

    return flg;
}
