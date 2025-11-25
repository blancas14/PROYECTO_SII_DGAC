$(function () {
    $FRMSAVEMARCADORTRABAJADOR = $("#frmSaveMarcadorTrabajador");

    buildListBoxMTrabajador();
    buildListBoxMarcadorTrabajador();

    $("#frmSaveMarcadorTrabajador").submit(function (e) {
        e.preventDefault();
        buildListBoxMTrabajador();
        buildListBoxMarcadorTrabajador();
    });

    $("#frmSaveMarcadorTrabajador").on("reset", function (e) {
        e.preventDefault();
        $("#NOMBRE_COMPLETO", $FRMSAVEMARCADORTRABAJADOR).val("");
        $("#ID_MTRABAJADOR", $FRMSAVEMARCADORTRABAJADOR).val("");
        buildListBoxMTrabajador();
        buildListBoxMarcadorTrabajador();
    });

    $(".sync", $FRMSAVEMARCADORTRABAJADOR).click(function (e) {
        e.preventDefault();
        var objData = {
            XID_MARCADOR_ASISTENCIA: $("#XID_MARCADOR_ASISTENCIA", $FRMSAVEMARCADORTRABAJADOR).val()
        };
        bootbox.confirm('<i class="fa fa-exclamation"></i><h3>¿Está seguro de que desea continuar?</h3>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/MarcadorAsistencia/AjaxLoadTempTrabajador",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            showErrorModelState("frmSaveMarcadorTrabajador", data.Errors);
                        } else {
                            buildListBoxMTrabajador();
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });

    $(".moveall", $FRMSAVEMARCADORTRABAJADOR).click(function (e) {
        e.preventDefault();
        var objData = {
            XID_MARCADOR_ASISTENCIA: $("#XID_MARCADOR_ASISTENCIA", $FRMSAVEMARCADORTRABAJADOR).val()
        };
        bootbox.confirm('<i class="fa fa-exclamation"></i><h3>¿Está seguro de que desea continuar?</h3>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/MarcadorAsistencia/AjaxMoveAllMarcadorTrabajador",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {

                        } else {
                            buildListBoxMarcadorTrabajador();
                            buildListBoxMTrabajador();
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});

function buildListBoxMTrabajador() {
    $(".list-group", "#listBoxMTrabajador").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/MarcadorAsistencia/AjaxSearchTempTrabajador"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_MARCADOR_ASISTENCIA: $("#XID_MARCADOR_ASISTENCIA", $FRMSAVEMARCADORTRABAJADOR).val(),
                    NOMBRE_COMPLETO: $("#NOMBRE_COMPLETO", $FRMSAVEMARCADORTRABAJADOR).val(),
                    ID_MTRABAJADOR: $("#ID_MTRABAJADOR", $FRMSAVEMARCADORTRABAJADOR).intVal()
                };
            }
        }
    });

    $(".list-group", "#listBoxMTrabajador").kendoListView({
        dataSource: dataSource,
        selectable: true,
        template: '<div class="list-group-item">#: ucwords(NOMBRE_COMPLETO, true) # <br> <strong>#: leftPad(ID_MTRABAJADOR, 6) #</strong></div>',
        dataBound: function () {
            var total = dataSource.total();;
            $(".info", "#listBoxMTrabajador").html(total);
        }
    });
}

function buildListBoxMarcadorTrabajador() {
    $(".list-group", "#listBoxMarcadorTrabajador").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/MarcadorAsistencia/AjaxSearchMarcadorTrabajador"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_MARCADOR_ASISTENCIA: $("#XID_MARCADOR_ASISTENCIA", $FRMSAVEMARCADORTRABAJADOR).val(),
                    NOMBRE_COMPLETO: $("#NOMBRE_COMPLETO", $FRMSAVEMARCADORTRABAJADOR).val(),
                    ID_MTRABAJADOR: $("#ID_MTRABAJADOR", $FRMSAVEMARCADORTRABAJADOR).intVal()
                };
            }
        }
    });

    $(".list-group", "#listBoxMarcadorTrabajador").kendoListView({
        dataSource: dataSource,
        selectable: true,
        template: '<div class="list-group-item">#: NOMBRE_COMPLETO.toUpperCase() # <br><small>#: ucwords(DESCRIPCION, true) #</small> <br> <strong>#: leftPad(ID_MTRABAJADOR, 6) #</strong></div>',
        dataBound: function () {
            var total = dataSource.total();;
            $(".info", "#listBoxMarcadorTrabajador").html(total);
        }
    });
}