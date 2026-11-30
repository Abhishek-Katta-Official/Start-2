const createText = (text) => ({ type: 'text', text });

export function createDocument(blocks) {
  const content = blocks.flatMap((block) => {
    if (block.heading) {
      return [{ type: 'heading', attrs: { level: 3 }, content: [createText(block.heading)] }];
    }

    if (block.bullets) {
      return block.bullets.length === 0
        ? []
        : [
            {
              type: 'bulletList',
              content: block.bullets.map((item) => ({
                type: 'listItem',
                content: [{ type: 'paragraph', content: [createText(item)] }],
              })),
            },
          ];
    }

    return [{ type: 'paragraph', content: [createText(block.paragraph)] }];
  });

  return { type: 'doc', version: 1, content };
}
