export interface ButtonHighlight {
  isHighlighted: boolean;
  isPressed: boolean;
  handlers: {
    onHoverIn: () => void;
    onHoverOut: () => void;
    onFocus: () => void;
    onBlur: () => void;
    onPressIn: () => void;
    onPressOut: () => void;
  };
}