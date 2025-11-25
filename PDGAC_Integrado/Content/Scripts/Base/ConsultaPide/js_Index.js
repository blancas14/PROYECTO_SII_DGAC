$(document).ready(function () {
    $(window).load(function () {
      
    });


    $('ul.nav-tabs li').click(function (e) {
        $(".div_info").html('');
        CleanAllInput();
    });
    

    //RENIEC
    $("#btnResetDNI").click(function () {
        $("#div_InformacionRENIEC").html("");
        $("#NUMERO_DOCUMENTO").val('');
        $("#NUMERO_DOCUMENTO").focus();
    });

    //MIGRACIONES
    $("#btnResetCE").click(function () {
        $("#div_InformacionCE").html("");
        $("#NUMERO_DOCUMENTO_CE").val('');
        $("#NUMERO_DOCUMENTO_CE").focus();
    });

    //SUNARP
    $("#btnResetSUNAR").click(function () {
        $("#div_InformacionSUNARPRS").html("");
        $("#SUNARP_RAZON_SOCIAL").val('');
        $("#SUNARP_RAZON_SOCIAL").focus();
        
    });

    $("#BtnRefreshTitu").click(function () {
        $("#div_InformacionSUNARPTITU").html("");
        $("#cbxTipoParticipante").val('');
        $("#div_PN").hide();
        $("#div_PJ").hide();
    });

    $("#BtnRefreshNave").click(function () {
        $("#div_InformacionSUNARPNave").html("");
        $("#TXT_NAVE").val('');
    });

    $("#BtnRefreshVigencia").click(function () {
        $("#div_InformacionSUNARPVigencia").html("");
        $("#cbxZonaRegistral").val('');
        $("#TXT_NRO_PARTIDA").val('');
        $("#cbxAreaRegistral").val('');
    });
    

    //SUNAT
    $("#btnResetSUNATT").click(function () {
        $("#div_InformacionSUNATRS").html("");
        $("#SUNAT_RAZON_SOCIAL").val('');
    });

    $("#btnResetRUC").click(function () {
        $("#div_InformacionRUC").html("");
        $("#TXT_NUMERO_RUC").val('');
    });

    //INPE
    $("#BtnRefreshINPE").click(function () {
        $("#div_InformacionINPE").html("");
        $("#INPE_APELLIDO_PATERNO").val('');
        $("#INPE_APELLIDO_MATERNO").val('');
        $("#INPE_NOMBRE").val('');
    });
    

});

function isTrue(obj) {
    if (obj == "") {
        return false;
    } else if (obj == null) {
        return false;
    } else if (obj == 0) {
        return false;
    } else if (obj === false) {
        return false;
    } else {
        return true;
    }
}

function CleanAllInput() {
    $('input[type=text]').each(function () {
        $(this).val('');
    })
}
