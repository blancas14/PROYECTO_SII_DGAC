$(function () {
    $FRMSAVELOGASISTENCIA = $("#frmSaveLogAsistencia");

    buildGridLogAsistencia();

    $(".refresh", $FRMSAVELOGASISTENCIA).click(function (e) {
        e.preventDefault();
        var objData = {
            XID_MARCADOR_ASISTENCIA: $("#XID_MARCADOR_ASISTENCIA", $FRMSAVELOGASISTENCIA).val()
        };
        bootbox.confirm('<i class="fa fa-exclamation"></i><h3>¿Está seguro de que desea continuar?</h3>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/MarcadorAsistencia/AjaxSyncInOutAsistencia",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            showErrorModelState("frmSaveLogAsistencia", data.Errors);
                        } else {
                            buildGridLogAsistencia();
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});

function buildGridLogAsistencia() {
    $("#gridLogAsistencia").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/MarcadorAsistencia/AjaxSearchLogAsistencia"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_MARCADOR_ASISTENCIA: $("#XID_MARCADOR_ASISTENCIA", $FRMSAVELOGASISTENCIA).val(),
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "Data",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_LOG_ASISTENCIA: { type: "string" },
                    XID_MARCADOR_ASISTENCIA: { type: "string" },
                    ID_MTRABAJADOR: { type: "number" },
                    XFECHA_TIEMPO: { type: "string" },
                    IN_OUT: { type: "number" },
                    COD_VERIFICACION: { type: "number" },
                    NOMBRE_COMPLETO: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridLogAsistencia").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        selectable: true,
        columns: [
            {
                field: "XID_LOG_ASISTENCIA",
                title: "XID_LOG_ASISTENCIA",
                hidden: true
            }, {
                field: "ID_MTRABAJADOR",
                title: "ID",
                template: "#= leftPad(ID_MTRABAJADOR, 6) #",
                width: 80
            }, {
                field: "NOMBRE_COMPLETO",
                title: "NOMBRES",
                template: "#= ucwords(NOMBRE_COMPLETO, true) #",
                width: 150
            }, {

                field: "XFECHA_TIEMPO",
                title: "TIEMPO",
                width: 100
            }, {
                field: "IN_OUT",
                title: "MODO",
                width: 80
            }]
    });
}
