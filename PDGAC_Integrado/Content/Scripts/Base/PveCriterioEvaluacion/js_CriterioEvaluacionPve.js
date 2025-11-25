$(function () {
    $FRMSAVECRITERIOEVALUACIONPVE = $("#frmSaveCriterioEvaluacionPve");

    var currentTarget = null;

    buildGridOpcionCriterioEval();

    //$("input[name=ID_CONTROL_FORMULARIO_PVE]", $FRMSAVECRITERIOEVALUACIONPVE).change(function () {
    //    if ($(this).val() == "1") {
    //        $("#tabRegistroOpcion > div").hide();
    //    } else {
    //        $("#tabRegistroOpcion > div").show();
    //    }
    //});

    $(".cancel", $FRMSAVECRITERIOEVALUACIONPVE).click(function (e) {
        e.preventDefault();
        clearInputs("tabRegistroOpcion");
        currentTarget = null;
    });

    $(".save", $FRMSAVECRITERIOEVALUACIONPVE).click(function (e) {
        e.preventDefault();
        var grid = $("#gridOpcionCriterioEval").data("kendoGrid");
        var validators = [
            { control: "OPCION_CRITERIO", validators: ["required"] }
        ];
        if (validateInputs("tabRegistroOpcion", validators)) {
            if (currentTarget != null) {
                var dataItem = grid.dataItem(currentTarget);
                dataItem.set("XID_OPCION_CRITERIO_EVAL", $("#XID_OPCION_CRITERIO_EVAL", $FRMSAVECRITERIOEVALUACIONPVE).val());
                dataItem.set("XID_CRITERIO_EVALUACION_PVE", $("#XID_CRITERIO_EVALUACION_PVE", $FRMSAVECRITERIOEVALUACIONPVE).val());
                dataItem.set("DESCRIPCION", $("#OPCION_CRITERIO", $FRMSAVECRITERIOEVALUACIONPVE).val());
            } else {
                var dataItem = {
                    XID_OPCION_CRITERIO_EVAL: $("#XID_OPCION_CRITERIO_EVAL", $FRMSAVECRITERIOEVALUACIONPVE).val(),
                    XID_CRITERIO_EVALUACION_PVE: $("#XID_CRITERIO_EVALUACION_PVE", $FRMSAVECRITERIOEVALUACIONPVE).val(),
                    DESCRIPCION: $("#OPCION_CRITERIO", $FRMSAVECRITERIOEVALUACIONPVE).val()
                }
                grid.dataSource.add(dataItem);
            }
            currentTarget = null;
            clearInputs("tabRegistroOpcion");
        }
    });

    $("#gridOpcionCriterioEval").on("click", ".k-grid-edit-option", function (e) {
        e.preventDefault();
        var grid = $("#gridOpcionCriterioEval").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        $("#XID_OPCION_CRITERIO_EVAL", $FRMSAVECRITERIOEVALUACIONPVE).val(dataItem.XID_OPCION_CRITERIO_EVAL);
        $("#XID_CRITERIO_EVALUACION_PVE", $FRMSAVECRITERIOEVALUACIONPVE).val(dataItem.XID_CRITERIO_EVALUACION_PVE);
        $("#OPCION_CRITERIO", $FRMSAVECRITERIOEVALUACIONPVE).val(dataItem.DESCRIPCION);

        currentTarget = $(e.currentTarget).closest("tr");
    });

    $("#gridOpcionCriterioEval").on("click", ".k-grid-toggle-option", function (e) {
        e.preventDefault();
        var grid = $("#gridOpcionCriterioEval").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        console.log(dataItem);
        dataItem.set("FLG_ESTADO", dataItem.FLG_ESTADO ? false : true);
        currentTarget = null;
        clearInputs("tabRegistroOpcion");
    });

    $("#listViewCriterioEvaluacionPve").kendoSortable({
        disabled: ".disabled",
        placeholder: function (element) {
            return element.clone().addClass("k-state-hover").css("opacity", 0.65);
        },
        change: function (e) {
            var newIndex = e.newIndex;
            var oldIndex = e.oldIndex;
            $("#NewIndex", $FRMSAVECRITERIOEVALUACIONPVE).val(newIndex + 1);
            $("#OldIndex", $FRMSAVECRITERIOEVALUACIONPVE).val(oldIndex);
        }
    });

    $("#frmSaveCriterioEvaluacionPve").submit(function (e) {
        e.preventDefault();

        var formData = new FormData;
        formData.append("XID_CRITERIO_EVALUACION_PVE", $("#XID_CRITERIO_EVALUACION_PVE", this).val());
        formData.append("XID_DIM_EVALUACION_PVE", $("#XID_DIM_EVALUACION_PVE", this).val());
        formData.append("ID_CONTROL_FORMULARIO_PVE", $('[name="ID_CONTROL_FORMULARIO_PVE"]:checked', this).val());
        formData.append("NOMBRE_CRITERIO", $("#NOMBRE_CRITERIO", this).val());
        formData.append("DESCRIPCION", $("#DESCRIPCION", this).val());
        formData.append("FLG_COMENTARIO", $("#FLG_COMENTARIO", this).is(":checked"));
        formData.append("FLG_ESTADO", $("#FLG_ESTADO", this).is(":checked"));
        formData.append("NewIndex", $("#NewIndex", this).val());
        formData.append("OldIndex", $("#NRO_CRITERIO", this).val());

        $.each($("#gridOpcionCriterioEval").data("kendoGrid").dataSource.data(), function (key, value) {
            formData.append("List_Opcion_Criterio_Eval[" + key + "].XID_OPCION_CRITERIO_EVAL", value.XID_OPCION_CRITERIO_EVAL);
            formData.append("List_Opcion_Criterio_Eval[" + key + "].XID_CRITERIO_EVALUACION_PVE", value.XID_CRITERIO_EVALUACION_PVE);
            formData.append("List_Opcion_Criterio_Eval[" + key + "].NRO_OPCION_CRITERIO", key + 1);
            formData.append("List_Opcion_Criterio_Eval[" + key + "].DESCRIPCION", value.DESCRIPCION);;
            formData.append("List_Opcion_Criterio_Eval[" + key + "].FLG_ESTADO", value.FLG_ESTADO);
        });

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveCriterioEvaluacion/AjaxSaveCriterioEvaluacionPve",
            contentType: false,
            processData: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveCriterioEvaluacionPve", data.Errors);
                } else {
                    buildPartialCriterioEvaluacionPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});

function buildGridOpcionCriterioEval() {
    $("#gridOpcionCriterioEval").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveCriterioEvaluacion/AjaxSearchOpcionCriterioEval"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_CRITERIO_EVALUACION_PVE: $("#XID_CRITERIO_EVALUACION_PVE").val()
                };
            }
        },
        schema: {
            model: {
                fields: {
                    XID_OPCION_CRITERIO_EVAL: { type: "string" },
                    XID_CRITERIO_EVALUACION_PVE: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        }
    });

    var grid = $("#gridOpcionCriterioEval").kendoGrid({
        dataSource: dataSource,
        scrollable: false,
        columns: [
            {
                field: "XID_PARTE_PREGUNTA_EXAMEN",
                title: "XID_PARTE_PREGUNTA_EXAMEN",
                hidden: true
            }, {
                field: "XID_CRITERIO_EVALUACION_PVE",
                title: "XID_CRITERIO_EVALUACION_PVE",
                hidden: true
            }, {

                field: "DESCRIPCION",
                title: "OPCIÓN",
                template: "# if (FLG_ESTADO == true) {# <span>#=DESCRIPCION#</span> # } else {# <s>#=DESCRIPCION#</s> #} #",
                width: 200
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "# if (FLG_ESTADO == true) {# <button type='button' class='btn btn-primary btn-sm k-grid-edit-option' data-toggle='tooltip' data-placement='bottom' title='EDITAR OPCIÓN'><i class='fa fa-pencil'></i></button>  # } else {# <button type='button' class='btn btn-primary btn-sm btn-outline' data-toggle='tooltip' data-placement='bottom' title='EDITAR OPCIÓN' disabled='disabled'><i class='fa fa-pencil'></i></button> #} # " +
                        "# if (FLG_ESTADO == true) {# <button type='button' class='btn btn-danger btn-sm k-grid-toggle-option' data-toggle='tooltip' data-placement='bottom' title='ELIMINAR OPCIÓN'><i class='fa fa-toggle-off'></i></button> # } else {# <button type='button' class='btn btn-danger btn-sm btn-outline k-grid-toggle-option' data-toggle='tooltip' data-placement='bottom' title='RESTAURAR OPCIÓN'><i class='fa fa-toggle-on'></i></button> #} #",
                width: 80
            }]
    }).data("kendoGrid");

    grid.table.kendoSortable({
        filter: ">tbody >tr",
        hint: $.noop,
        cursor: "move",
        placeholder: function (element) {
            return element.clone().addClass("k-state-hover").css("opacity", 0.65);
        },
        container: "#gridOpcionCriterioEval tbody",
        change: function (e) {
            var dataItem = grid.dataSource.getByUid(e.item.data("uid"));
            grid.dataSource.remove(dataItem);
            grid.dataSource.insert(e.newIndex, dataItem);
        }
    });
}