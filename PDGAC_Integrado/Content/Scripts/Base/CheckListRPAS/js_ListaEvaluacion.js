FnListaEvaluacion = function () {
    var base = this;
    base.Ini = function (opts) {
        base.Controles.grid = opts.grid;
        base.Controles.data = opts.data;
    },
    base.Controles = {
        grid: null,
        data: null
    },
    base.GridTextColumn_Item = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="50" class="k-input k-textbox" name="Item" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_Norma = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="50" class="k-input k-textbox" name="Norma" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTxAreaColumn_Detalle = function (container, options) {
        $('<textarea maxlength="500" class="k-input k-textbox" required="required" data-bind="value: ' + options.field + '"></textarea>').appendTo(container);
    },
    base.GridChbxColumn_Evalua = function (container, options) {
        $('<input type="checkbox" data-bind="value: ' + options.field + '" />').appendTo(container);
    },

    base.LoadGrid = function () {
        //debugger;
        $("#" + base.Controles.grid).kendoGrid({
            dataSource: {
                data: base.Controles.data,
                schema: {
                    model: {
                        id: "DETALLE",
                        fields: {
                            XID_ITEM_LISTA_EVA_RPAS: { type: "string" },
                            XID_FORMATO_LISTA: { type: "string" },
                            XID_ITEM_ORIGEN_LISTA_EVA: { type: "string" },
                            ITEM: { nullable: true },
                            NORMA: { nullable: true },
                            DETALLE: { validation: { required: true, message: "Debe ingresar un detalle" } },
                            FLG_CALIFICACION: { type: "boolean" },
                        }
                    }
                }
            },
            pageable: false,
            toolbar: [{
                name: "create",
                text: "Nuevo Item"
            }],
            columns: [
                { field: "ITEM", title: "ITEM", editor: base.GridTextColumn_Item, width: 100 },
                { field: "NORMA", title: "NORMA", editor: base.GridTextColumn_Norma, width: 120 },
                { field: "DETALLE", title: "DETALLE", editor: base.GridTxAreaColumn_Detalle, width: 350 },
                { field: "FLG_CALIFICACION", title: "Se <br>califica?", template: "# if (FLG_CALIFICACION == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #", width: 100, editable: function (e) { return false; } },
                { command: [{ name: "edit", text: { edit: "Editar", update: "Actualizar", cancel: "Eliminar" } }, { name: "destroy", text: "Eliminar" }], title: "&nbsp;", width: 220 }],
            editable: {
                mode: "inline",
                createAt: "bottom"
            }
        });
    }
};

var data = [];

$.getJSON("/CheckListRPAS/ListaItemEvaluacion?XID_FORMATO_LISTA=" + $.trim($("#XID_HFORMATO_LISTA").val()), function (data) {

    var VarFnListaEvaluacion = new FnListaEvaluacion();
    VarFnListaEvaluacion.Ini({
        grid: 'div_ListaEvaluacion',
        data: data.L_GEND_ITEM
    });
    VarFnListaEvaluacion.LoadGrid();
});

$('body').on("click", ".btnRegistrarLista", function () {
    debugger;
    //ITEM DE VALIDACION
    var lItem = [];
    var _cont = 1;
    $.each($("#div_ListaEvaluacion").data().kendoGrid.dataSource.view(), function (key, value) {
        lItem.push({
            XID_ITEM_LISTA_EVA_RPAS: value.XID_ITEM_LISTA_EVA_RPAS,
            XID_FORMATO_LISTA: value.XID_FORMATO_LISTA,
            XID_ITEM_ORIGEN_LISTA_EVA: value.XID_ITEM_ORIGEN_LISTA_EVA,
            ITEM: value.ITEM,
            NORMA: value.NORMA,
            DETALLE: value.DETALLE,
            FLG_CALIFICACION: value.FLG_CALIFICACION,
            ORDEN: _cont++
        });
    });

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/CheckListRPAS/SaveLista',
        type: 'POST',
        data: JSON.stringify({
            XID_HFORMATO_LISTA: $("#XID_HFORMATO_LISTA").val().trim(),
            lItem: lItem
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            if (!data.rpta) {
                errorAddModelo("divError", "ulListaError", data.errores);
            } else {
                $("#contenedor").modal('hide');
                toastr.success(data.message, 'SII_DGAC');
            }

            desbloqObject();

        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });

});
