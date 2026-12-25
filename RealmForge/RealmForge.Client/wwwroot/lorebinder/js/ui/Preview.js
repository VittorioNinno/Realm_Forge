/** The preview pane: the document rendered as the printed manual, and the tab title kept to its title. */
export class Preview {
  constructor(element, renderer) {
    this.element = element;
    this.renderer = renderer;
  }

  render(doc) {
    this.element.innerHTML = this.renderer.render(doc);
    document.title = doc.title || 'Lorebinder';
  }
}
