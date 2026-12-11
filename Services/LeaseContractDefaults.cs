using ApartamentosRenta.Models;

namespace ApartamentosRenta.Services;

public static class LeaseContractDefaults
{
    public const string TitleEs = "Contrato de arrendamiento residencial";
    public const string SubtitleEs = "Alquiler de apartamento · Estados Unidos";

    public const string TitleEn = "Residential lease agreement";
    public const string SubtitleEn = "Apartment rental · United States";

    public const string NoticeHtml = """
        <strong>Importante:</strong> Este acuerdo aplica a <strong>{{PropertyTitle}}</strong> en {{Address}}, {{City}}.
        Los montos mostrados se basan en el alquiler mensual de {{MonthlyRent}}. Las leyes estatales y locales pueden variar.
        Este documento no constituye asesoría legal.
        """;

    public const string NoticeHtmlEn = """
        <strong>Important:</strong> This agreement applies to <strong>{{PropertyTitle}}</strong> at {{Address}}, {{City}}.
        The amounts shown are based on the monthly rent of {{MonthlyRent}}. State and local laws may vary.
        This document is not legal advice.
        """;

    public const string BodyHtml = """
        <section class="contract-section">
            <h2>1. Partes y propiedad</h2>
            <p>
                Este Contrato de Arrendamiento Residencial (“Contrato”) se celebra entre
                <strong>{{LandlordName}}</strong> (“Arrendador”) y el arrendatario firmante (“Arrendatario”).
            </p>
            <p>
                El Arrendador entrega en arrendamiento al Arrendatario la unidad residencial conocida como
                <strong>{{PropertyTitle}}</strong>, ubicada en
                <strong>{{Address}}, {{City}}</strong> (“Propiedad”),
                con {{Bedrooms}} habitación(es) y {{Bathrooms}} baño(s),
                aproximadamente {{SquareFeet}} m², para uso exclusivo como residencia privada.
            </p>
        </section>
        <section class="contract-section">
            <h2>2. Plazo</h2>
            <p>
                El plazo del arrendamiento comienza el <span class="contract-blank">__ / __ / ____</span>
                y termina el <span class="contract-blank">__ / __ / ____</span>,
                salvo terminación anticipada conforme a este Contrato o la ley aplicable en EE. UU.
            </p>
        </section>
        <section class="contract-section">
            <h2>3. Alquiler</h2>
            <ul>
                <li>Alquiler mensual: <strong>{{MonthlyRent}}</strong>, pagadero el primer día de cada mes.</li>
                <li>Cargo por mora: <strong>{{LateFee}}</strong> o el máximo permitido por la ley del estado, el menor de los dos.</li>
                <li>Método de pago: Zelle a <strong>{{ZelleContact}}</strong>, cheque certificado u otro método aprobado por escrito por el Arrendador.</li>
            </ul>
        </section>
        <section class="contract-section">
            <h2>4. Depósito de seguridad</h2>
            <p>
                El Arrendatario pagará un depósito de seguridad de <strong>{{SecurityDeposit}}</strong> (equivalente a un mes de alquiler)
                antes de la ocupación. El depósito no es alquiler y no puede usarse como último mes salvo acuerdo escrito.
            </p>
            <ul>
                <li>El Arrendador puede deducir alquileres impagos, daños más allá del uso normal y otros cargos permitidos por ley.</li>
                <li>El saldo se devolverá con un desglose dentro del plazo exigido por la ley del estado aplicable.</li>
            </ul>
        </section>
        <section class="contract-section">
            <h2>5. Montos de visita y mudanza</h2>
            <ul>
                <li>Depósito de visita / reserva: <strong>{{VisitDeposit}}</strong></li>
                <li>Primer mes + depósito de seguridad: <strong>{{FirstMonthTotal}}</strong></li>
                <li>Total estimado al mudarse (incluye depósito de visita): <strong>{{MoveInTotal}}</strong></li>
            </ul>
        </section>
        <section class="contract-section">
            <h2>6. Teléfonos celulares y dispositivos</h2>
            <ul>
                <li>El Arrendatario puede usar teléfonos y dispositivos inalámbricos conforme a la ley federal, estatal y local de EE. UU.</li>
                <li>El Arrendador no garantiza señal celular ni internet en la unidad.</li>
                <li>No se permiten antenas externas o amplificadores sin consentimiento escrito del Arrendador y cumplimiento de la FCC.</li>
            </ul>
        </section>
        <section class="contract-section">
            <h2>7. Servicios, mantenimiento y acceso</h2>
            <p>El Arrendatario paga los servicios salvo addendum. El Arrendador mantiene la habitabilidad según la ley y puede ingresar con aviso razonable.</p>
        </section>
        <section class="contract-section">
            <h2>8. Uso, mascotas y cumplimiento</h2>
            <p>El Arrendatario cumplirá las reglas del edificio y todas las leyes de EE. UU. Mascotas, tabaco y modificaciones requieren aprobación escrita.</p>
        </section>
        <section class="contract-section">
            <h2>9. Ley aplicable</h2>
            <p>Este Contrato se rige por la ley de arrendamientos del estado y local aplicable en EE. UU. Las modificaciones deben ser por escrito y firmadas por ambas partes.</p>
        </section>
        """;

    public const string BodyHtmlEn = """
        <section class="contract-section">
            <h2>1. Parties and property</h2>
            <p>
                This Residential Lease Agreement (“Agreement”) is entered into between
                <strong>{{LandlordName}}</strong> (“Landlord”) and the signing tenant (“Tenant”).
            </p>
            <p>
                Landlord leases to Tenant the residential unit known as
                <strong>{{PropertyTitle}}</strong>, located at
                <strong>{{Address}}, {{City}}</strong> (“Property”),
                with {{Bedrooms}} bedroom(s) and {{Bathrooms}} bathroom(s),
                approximately {{SquareFeet}} m², for exclusive use as a private residence.
            </p>
        </section>
        <section class="contract-section">
            <h2>2. Term</h2>
            <p>
                The lease term begins on <span class="contract-blank">__ / __ / ____</span>
                and ends on <span class="contract-blank">__ / __ / ____</span>,
                unless earlier terminated under this Agreement or applicable U.S. law.
            </p>
        </section>
        <section class="contract-section">
            <h2>3. Rent</h2>
            <ul>
                <li>Monthly rent: <strong>{{MonthlyRent}}</strong>, due on the first day of each month.</li>
                <li>Late fee: <strong>{{LateFee}}</strong> or the maximum allowed by state law, whichever is less.</li>
                <li>Payment method: Zelle to <strong>{{ZelleContact}}</strong>, certified check, or another method approved in writing by Landlord.</li>
            </ul>
        </section>
        <section class="contract-section">
            <h2>4. Security deposit</h2>
            <p>
                Tenant will pay a security deposit of <strong>{{SecurityDeposit}}</strong> (equal to one month’s rent)
                before occupancy. The deposit is not rent and may not be used as last month’s rent unless agreed in writing.
            </p>
            <ul>
                <li>Landlord may deduct unpaid rent, damage beyond normal wear and tear, and other charges allowed by law.</li>
                <li>Any balance will be returned with an itemization within the time required by applicable state law.</li>
            </ul>
        </section>
        <section class="contract-section">
            <h2>5. Tour and move-in amounts</h2>
            <ul>
                <li>Tour / reservation deposit: <strong>{{VisitDeposit}}</strong></li>
                <li>First month + security deposit: <strong>{{FirstMonthTotal}}</strong></li>
                <li>Estimated move-in total (includes tour deposit): <strong>{{MoveInTotal}}</strong></li>
            </ul>
        </section>
        <section class="contract-section">
            <h2>6. Cell phones and devices</h2>
            <ul>
                <li>Tenant may use phones and wireless devices in accordance with federal, state, and local U.S. law.</li>
                <li>Landlord does not guarantee cell signal or internet service in the unit.</li>
                <li>External antennas or boosters are not allowed without Landlord’s written consent and FCC compliance.</li>
            </ul>
        </section>
        <section class="contract-section">
            <h2>7. Utilities, maintenance, and access</h2>
            <p>Tenant pays utilities unless an addendum states otherwise. Landlord maintains habitability as required by law and may enter with reasonable notice.</p>
        </section>
        <section class="contract-section">
            <h2>8. Use, pets, and compliance</h2>
            <p>Tenant will follow building rules and all applicable U.S. laws. Pets, tobacco, and alterations require written approval.</p>
        </section>
        <section class="contract-section">
            <h2>9. Governing law</h2>
            <p>This Agreement is governed by applicable U.S. state and local landlord-tenant law. Amendments must be in writing and signed by both parties.</p>
        </section>
        """;

    public static LeaseContract CreateForProperty(int propiedadId) => new()
    {
        PropiedadId = propiedadId,
        Title = TitleEs,
        Subtitle = SubtitleEs,
        NoticeHtml = NoticeHtml,
        BodyHtml = BodyHtml,
        UpdatedAt = DateTime.UtcNow
    };

    /// <summary>Public page content: English template when culture is EN; otherwise DB/Spanish defaults.</summary>
    public static (string Title, string Subtitle, string NoticeHtml, string BodyHtml) ResolveForPublic(LeaseContract? contract)
    {
        if (SiteCulture.IsEnglish)
        {
            return (TitleEn, SubtitleEn, NoticeHtmlEn, BodyHtmlEn);
        }

        var source = contract ?? CreateForProperty(0);
        return (source.Title, source.Subtitle, source.NoticeHtml, source.BodyHtml);
    }
}
