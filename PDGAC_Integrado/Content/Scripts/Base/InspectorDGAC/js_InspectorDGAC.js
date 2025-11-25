$(function () {
    $FRMSAVEINSPECTORDGAC = $("#frmSaveInspectorDGAC");

    $("#XID_DIRECCION_MTC", $FRMSAVEINSPECTORDGAC).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_DIRECCION_MTC",
        change: function (e) {
            (this.select() == -1) && this.value("");
            var objData = {
                XID_DIRECCION_MTC: $("#XID_DIRECCION_MTC", $FRMSAVEINSPECTORDGAC).val()
            };
            $.ajax({
                type: "GET",
                dataType: "json",
                url: "/InspectorDGAC/AjaxSelectCoordinacionTecnica",
                data: objData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    var options = [{
                        XID_COORDINACION_TECNICA: "",
                        DESCRIPCION: ""
                    }];
                    $.each(data, function (i, item) {
                        var option = {
                            XID_COORDINACION_TECNICA: item.XID_COORDINACION_TECNICA,
                            DESCRIPCION: item.DESCRIPCION
                        }
                        options.push(option);
                    });
                    var select = $("#XID_COORDINACION_TECNICA", $FRMSAVEINSPECTORDGAC).data("kendoComboBox");
                    select.setDataSource(options);
                    select.value("");
                    desbloqObject();
                }
            });
        }
    });
    
    $("#XID_COORDINACION_TECNICA", $FRMSAVEINSPECTORDGAC).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_COORDINACION_TECNICA",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#NOMBRE_COMPLETO", $FRMSAVEINSPECTORDGAC).css("width", "100%").kendoAutoComplete({
        filter: "contains",
        dataTextField: "NOMBRE_COMPLETO",
        minLength: 3,
        dataSource: {
            type: "json",
            serverFiltering: true,
            transport: {
                read: "/InspectorDGAC/AjaxSelectPersonaNatural",
                parameterMap: function (options, operation) {
                    return {
                        NOMBRE_COMPLETO: options.filter.filters[0].value
                    };
                }
            }
        },
        change: function (e) {
            var value = this.value();

            $("#XID_PERSONA_NATURAL", $FRMSAVEINSPECTORDGAC).val("");

            $.each(this.dataSource.view(), function (index, item) {
                if (value.toUpperCase() == item.NOMBRE_COMPLETO.toUpperCase()) {
                    $("#XID_PERSONA_NATURAL", $FRMSAVEINSPECTORDGAC).val(item.XPERSONANATURAL);
                }
            });

            !$("#XID_PERSONA_NATURAL", $FRMSAVEINSPECTORDGAC).val() && this.value("");
        }
    });

    $("#frmSaveInspectorDGAC").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_INSPECTOR_DGAC: $("#XID_INSPECTOR_DGAC", this).val(),
            XID_PERSONA_NATURAL: $("#XID_PERSONA_NATURAL", this).val(),
            XID_DIRECCION_MTC: $("#XID_DIRECCION_MTC", this).val(),
            XID_COORDINACION_TECNICA: $("#XID_COORDINACION_TECNICA", this).val(),
            NUMERO_RESOLUCION: $("#NUMERO_RESOLUCION", this).val(),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };

        bootbox.confirm('<i class="fa fa-exclamation"></i><h2>¿Está seguro de que desea guardar este registro?</h2>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/InspectorDGAC/AjaxSaveInspectorDGAC",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            showErrorModelState("frmSaveInspectorDGAC", data.Errors);
                        }
                        else {
                            buildGridInspectorDGAC();
                            $("#contenedor").modal("hide");
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});