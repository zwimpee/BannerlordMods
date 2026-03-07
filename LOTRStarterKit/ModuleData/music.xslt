<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
	<xsl:output omit-xml-declaration="yes"/>

	<!-- Identity transform - copy everything by default -->
	<xsl:template match="@*|node()">
		<xsl:copy>
			<xsl:apply-templates select="@*|node()"/>
		</xsl:copy>
	</xsl:template>

	<!-- Override the title screen music to use LOTR music -->
	<xsl:template match="music[@id='music_mount_and_blade_title_screen.ogg']">
		<music
			id="music_lotr_main_menu.ogg"
			name="lotr_main_menu.ogg"
			flags="0x400080"
			continue_flags="0x400080" />
	</xsl:template>

</xsl:stylesheet>
