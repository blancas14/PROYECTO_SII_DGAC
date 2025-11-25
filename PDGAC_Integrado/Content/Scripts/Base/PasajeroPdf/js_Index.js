$(document).ready(function () {

    

    $("#l_T_Genm_Persona_Juridica_Idx").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            $('#divPDF').html('');
            if ($("#l_T_Genm_Persona_Juridica_Idx").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                this.value([0]);
            }

        }
    });

    $("#ID_ANO_ID").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $('#divPDF').html('');
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#ID_MES_INICIO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $('#divPDF').html('');
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#ID_MES_FIN").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $('#divPDF').html('');
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });



    $("#btnBuscar").click(function () {

        if (validDatos1()) {
            cargarPdf();
        }
    });


});


function validDatos1() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_T_Genm_Persona_Juridica_Idx").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Idx").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_Persona_Juridica_Idx_taglist l_T_Genm_Persona_Juridica_Idx_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_Persona_Juridica_Idx": [{ ErrorMessage: "Debe seleccionar una empresa" }] })
    }
    if ($("#ID_ANO_ID").data("kendoComboBox").value() == null || $("#ID_ANO_ID").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_ANO_ID_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_ANO_ID": [{ ErrorMessage: "Debe seleccionar el año" }] });
    }
    if ($("#ID_MES_INICIO").data("kendoComboBox").value() == null || $("#ID_MES_INICIO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_MES_INICIO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_MES_INICIO": [{ ErrorMessage: "Debe seleccionar el mes inicial" }] });
    }
    if ($("#ID_MES_FIN").data("kendoComboBox").value() == null || $("#ID_MES_FIN").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_MES_FIN_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_MES_FIN": [{ ErrorMessage: "Debe seleccionar el mes final" }] });
    }
    if ($("#ID_MES_INICIO").data("kendoComboBox").value() > $("#ID_MES_FIN").data("kendoComboBox").value()) {
        flg = false;
        $('[aria-owns="ID_MES_INICIO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_MES_INICIO": [{ ErrorMessage: "El mes inicial no puede ser mayor que el mes final" }] });
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>Nóo se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function cargarPdf() {

    $.ajax({
        type: 'GET',
        url: '/PasajeroPdf/ViewPdf',
        datatype: "html",
        data: {
            Id_Persona_Juridica: $.trim($("#l_T_Genm_Persona_Juridica_Idx").data("kendoMultiSelect").value().join()),
            Id_Ano: $("#ID_ANO_ID").data("kendoComboBox").value(),
            Id_Mes_Inicio: $("#ID_MES_INICIO").data("kendoComboBox").value(),
            Id_Mes_Fin: $("#ID_MES_FIN").data("kendoComboBox").value()
        },
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            
            $('#divPDF').html(data);
            desbloqObject();
        },
        error: function (request, status, error) {
            alert('error');
            desbloqObject();
        }
    });

}




$(document).on("click", "#btnUnirPDF", function () {   

    var dataUids = $('[data-uid]').map(function () {
        return $(this).data('uid');
    }).get();

    var strDataUids = dataUids.join(',');

    if (strDataUids === "") {
        bootbox.alert("Debe mostrar al menos un PDF en la vista para unir.");
        return; 
    }

    console.log(strDataUids);
    
    var Id_Persona_Juridica = $.trim($("#l_T_Genm_Persona_Juridica_Idx").data("kendoMultiSelect").value().join());
    var Id_Ano = $("#ID_ANO_ID").data("kendoComboBox").value();
    var Id_Mes_Inicio = $("#ID_MES_INICIO").data("kendoComboBox").value();
    var Id_Mes_Fin = $("#ID_MES_FIN").data("kendoComboBox").value();
    

    var strRuta = "/PasajeroPDF/DownloadPDF?"
    strRuta += "Id_Persona_Juridica=" + Id_Persona_Juridica;
    strRuta += "&Id_Ano=" + Id_Ano;
    strRuta += "&Id_Mes_Inicio=" + Id_Mes_Inicio;
    strRuta += "&Id_Mes_Fin=" + Id_Mes_Fin;
    strRuta += "&Id_Vuelos_Perturbadores=" + strDataUids;

    window.open(strRuta);
    

});


$(document).on("click", ".btnPDF", function () {

    var Id_Ano = $("#ID_ANO_ID").data("kendoComboBox").value();
    var Index = $(this).data("numero");
       
    var strRuta = "/PasajeroPDF/DesccargarPDF?"
    strRuta += "Id_Ano=" + Id_Ano;
    strRuta += "&Index=" + Index;

    window.open(strRuta);


});


$(document).on("click", ".btnDescartar", function () {

    var uid = $(this).data('id');
    $('[data-uid="' + uid + '"]').parent().remove();
    


});